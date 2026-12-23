using System.Globalization;
using System.Text;

namespace Imapster.HtmlViewer.Parsing;

/// <summary>
/// A hand-written tokenizer for <c>&lt;style&gt;</c> block text: it strips comments,
/// splits top-level <c>@media</c> blocks and rules, and returns the rules whose media
/// condition matches the given viewport width. Written as brace-depth scans and splits
/// instead of regex, in line with the parser's performance style.
/// </summary>
public static class CssStyleBlock
{
    /// <summary>
    /// Parses stylesheet text into the rules that apply at <paramref name="viewportWidth"/>.
    /// A width of 0 means "unknown": media-scoped rules never apply (mirroring a desktop
    /// browser's wide viewport), only unconditional rules are returned.
    /// </summary>
    public static IReadOnlyList<CssRule> Parse(string css, double viewportWidth)
    {
        if (string.IsNullOrWhiteSpace(css))
            return Array.Empty<CssRule>();

        var rules = new List<CssRule>();
        ParseStatements(StripCssComments(css), viewportWidth, active: true, rules);
        return rules;
    }

    /// <summary>
    /// Scans top-level statements: statement at-rules (<c>@import</c>, <c>@charset</c>) are
    /// skipped, <c>@media</c> blocks are recursed into with the condition folded into
    /// <paramref name="active"/>, and <c>selector-list { declarations }</c> rules are parsed.
    /// </summary>
    private static void ParseStatements(string text, double viewportWidth, bool active, List<CssRule> rules)
    {
        var i = 0;
        while (i < text.Length)
        {
            var open = text.IndexOf('{', i);
            if (open < 0)
                break;

            var head = text[i..open].Trim();

            // A statement at-rule ends with ';': everything before it belongs to a statement
            // that has no block, so advance past it and look at the next statement.
            if (head.StartsWith('@') && head.IndexOf(';') >= 0)
            {
                i = open; // the '{' belongs to the next statement; restart after the ';'
                var semi = text.IndexOf(';', i);
                i = semi >= 0 ? semi + 1 : open;
                continue;
            }

            var close = MatchingBrace(text, open);
            if (close < 0)
                break;
            var block = text[(open + 1)..close];
            i = close + 1;

            if (head.Length == 0)
                continue;

            if (head[0] == '@')
            {
                if (TryGetMediaCondition(head, out var condition))
                    ParseStatements(block, viewportWidth, active && MediaMatches(condition, viewportWidth), rules);
                // Any other at-rule (@font-face, @keyframes, @supports, ...) contains no
                // element rules in email CSS; skip it.
                continue;
            }

            var rule = CssRule.Parse(head, block);
            if (rule is not null && active)
                rules.Add(rule);
        }
    }

    /// <summary>
    /// Returns the index of the brace that closes the one at <paramref name="open"/>,
    /// or -1 when the block is unterminated.
    /// </summary>
    private static int MatchingBrace(string text, int open)
    {
        var depth = 0;
        for (var i = open; i < text.Length; i++)
        {
            if (text[i] == '{')
                depth++;
            else if (text[i] == '}' && --depth == 0)
                return i;
        }
        return -1;
    }

    /// <summary>
    /// Extracts the condition from an <c>@media</c> at-rule head such as
    /// <c>@media only screen and (max-width:480px)</c>.
    /// </summary>
    private static bool TryGetMediaCondition(string head, out string condition)
    {
        condition = string.Empty;
        var rest = head[1..].TrimStart();
        if (!rest.StartsWith("media", StringComparison.OrdinalIgnoreCase))
            return false;

        condition = rest["media".Length..].Trim();
        return true;
    }

    /// <summary>
    /// Checks a media list (<c>q1, q2</c>): the condition matches when any of its queries
    /// matches. An unknown viewport width (0) never matches.
    /// </summary>
    private static bool MediaMatches(string condition, double viewportWidth)
    {
        if (viewportWidth <= 0 || string.IsNullOrWhiteSpace(condition))
            return false;

        foreach (var query in condition.Split(','))
        {
            if (QueryMatches(query, viewportWidth))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Checks one media query: an optional <c>only</c> prefix, a media type
    /// (<c>all</c>/<c>screen</c> match; anything else never applies) and
    /// <c>and</c>-joined feature conditions. A feature that is not understood
    /// makes the query fail, so unknown conditions are never applied.
    /// </summary>
    private static bool QueryMatches(string query, double viewportWidth)
    {
        var pos = 0;
        while (pos < query.Length)
        {
            if (char.IsWhiteSpace(query[pos]))
            {
                pos++;
                continue;
            }

            string token;
            if (query[pos] == '(')
            {
                var end = query.IndexOf(')', pos);
                if (end < 0)
                    return false;
                token = query[pos..(end + 1)];
                pos = end + 1;
            }
            else
            {
                var start = pos;
                while (pos < query.Length && !char.IsWhiteSpace(query[pos]) && query[pos] != '(')
                    pos++;
                token = query[start..pos];
            }

            if (token.Equals("and", StringComparison.OrdinalIgnoreCase) ||
                token.Equals("only", StringComparison.OrdinalIgnoreCase))
                continue;

            if (token[0] == '(')
            {
                if (!FeatureMatches(token[1..^1], viewportWidth))
                    return false;
            }
            else if (!token.Equals("all", StringComparison.OrdinalIgnoreCase) &&
                     !token.Equals("screen", StringComparison.OrdinalIgnoreCase))
            {
                // Unknown media type (print, tty, ...): never applies.
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Checks one feature condition such as <c>min-width:480px</c>. Only min/max-width in
    /// pixels are understood; anything else makes the query fail.
    /// </summary>
    private static bool FeatureMatches(string feature, double viewportWidth)
    {
        var parts = feature.Split(':', 2);
        if (parts.Length != 2)
            return false;

        var name = parts[0].Trim();
        var value = parts[1].Trim();
        if (!value.EndsWith("px", StringComparison.OrdinalIgnoreCase))
            return false;

        var numberText = value[..^2].Trim();
        if (!double.TryParse(numberText, NumberStyles.Float, CultureInfo.InvariantCulture, out var px))
            return false;

        return name.ToLowerInvariant() switch
        {
            "min-width" => viewportWidth >= px,
            "max-width" => viewportWidth <= px,
            _ => false // unknown feature: never applies
        };
    }

    /// <summary>
    /// Removes CSS comments (<c>/* ... */</c>) from stylesheet text as a single
    /// character scan, following the same pattern as the inline-style comment strip.
    /// </summary>
    private static string StripCssComments(string css)
    {
        var start = css.IndexOf("/*", StringComparison.Ordinal);
        if (start < 0)
            return css;

        var sb = new StringBuilder(css.Length);
        var pos = 0;

        while (start >= 0)
        {
            sb.Append(css, pos, start - pos);
            var end = css.IndexOf("*/", start + 2, StringComparison.Ordinal);
            if (end < 0)
            {
                pos = start;
                break;
            }
            pos = end + 2;
            start = css.IndexOf("/*", pos, StringComparison.Ordinal);
        }

        sb.Append(css, pos, css.Length - pos);
        return sb.ToString();
    }
}

/// <summary>
/// One parsed CSS rule: a comma-separated selector list and its declarations.
/// </summary>
public sealed class CssRule
{
    public IReadOnlyList<CssSelector> Selectors { get; }

    /// <summary>Declaration properties (lowercase) and values, in source order.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> Declarations { get; }

    private CssRule(IReadOnlyList<CssSelector> selectors, IReadOnlyList<KeyValuePair<string, string>> declarations)
    {
        Selectors = selectors;
        Declarations = declarations;
    }

    /// <summary>
    /// Parses one <c>selector-list { declarations }</c> statement, or returns null when no
    /// selector in the list is supported.
    /// </summary>
    internal static CssRule? Parse(string selectorList, string declarations)
    {
        var selectors = new List<CssSelector>();
        foreach (var part in selectorList.Split(','))
        {
            var selector = CssSelector.Parse(part);
            if (selector is not null)
                selectors.Add(selector);
        }

        if (selectors.Count == 0)
            return null;

        var parsedDeclarations = new List<KeyValuePair<string, string>>();
        foreach (var declaration in declarations.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = declaration.Split(':', 2);
            if (parts.Length != 2)
                continue;

            var name = parts[0].Trim().ToLowerInvariant();
            var value = StripImportant(parts[1].Trim());
            if (name.Length > 0 && value.Length > 0)
                parsedDeclarations.Add(new KeyValuePair<string, string>(name, value));
        }

        return new CssRule(selectors, parsedDeclarations);
    }

    private static string StripImportant(string value)
    {
        var index = value.IndexOf('!');
        if (index < 0)
            return value;

        var stripped = value[..index].TrimEnd();
        return string.IsNullOrEmpty(stripped) ? value : stripped;
    }
}

/// <summary>
/// A CSS selector limited to the subset the parser applies in this stage: <c>*</c>,
/// <c>tag</c> and <c>.class</c>. Anything else parses to null and the rule never applies.
/// </summary>
public sealed class CssSelector
{
    /// <summary>Required tag name (lowercase), or null for the universal selector.</summary>
    public string? Tag { get; }

    /// <summary>Required class name (lowercase), or null when the selector has none.</summary>
    public string? ClassName { get; }

    private CssSelector(string? tag, string? className)
    {
        Tag = tag;
        ClassName = className;
    }

    /// <summary>
    /// Parses one selector. Returns null for anything outside <c>*</c>, <c>tag</c> and
    /// <c>.class</c> (compound selectors, ids, pseudo-classes, ...).
    /// </summary>
    internal static CssSelector? Parse(string text)
    {
        text = text.Trim();
        if (text.Length == 0)
            return null;

        if (text == "*")
            return new CssSelector(tag: null, className: null);

        var i = 0;
        string? tag = null;

        // Tag name run.
        if (char.IsLetter(text[0]))
        {
            var start = i;
            while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '-'))
                i++;
            tag = text[start..i].ToLowerInvariant();
        }

        // Optional single class run.
        string? className = null;
        if (i < text.Length && text[i] == '.')
        {
            i++;
            var start = i;
            while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '_'))
                i++;
            className = text[start..i].ToLowerInvariant();
            if (className!.Length == 0)
                return null;
        }

        // Anything else (whitespace, #, :, [, combinators) is not supported yet.
        return i == text.Length ? new CssSelector(tag, className) : null;
    }

    /// <summary>
    /// Checks the selector against an element's tag name and space-separated class list.
    /// </summary>
    public bool Matches(string? tagName, string? className)
    {
        if (Tag is not null && !Tag.Equals(tagName, StringComparison.OrdinalIgnoreCase))
            return false;

        if (ClassName is not null)
        {
            if (string.IsNullOrEmpty(className))
                return false;

            var found = false;
            foreach (var part in className.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (ClassName.Equals(part, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    break;
                }
            }
            if (!found)
                return false;
        }

        return true;
    }
}