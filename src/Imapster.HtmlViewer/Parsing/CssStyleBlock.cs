using AngleSharp.Html.Dom;
using System.Collections.Frozen;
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

    /// <summary>Position in the concatenated stylesheet text; breaks specificity ties.</summary>
    public int SourceOrder { get; internal set; }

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
            var value = parts[1].Trim();
            if (name.Length > 0 && value.Length > 0)
                parsedDeclarations.Add(new KeyValuePair<string, string>(name, value));
        }

        return new CssRule(selectors, parsedDeclarations);
    }

    /// <summary>
    /// Returns the specificity of the most specific selector that matches the element,
    /// or null when no selector matches.
    /// </summary>
    internal int? MatchingSpecificity(IHtmlElement element)
    {
        int? best = null;
        foreach (var selector in Selectors)
        {
            if (selector.Matches(element) && (best is null || selector.Specificity > best))
                best = selector.Specificity;
        }
        return best;
    }
}

/// <summary>
/// Indexes the parsed rules so per-element matching stays cheap: rules are looked up
/// through frozen tag/class/id buckets, and only the candidates of an element's own
/// tag/classes/id get the full selector check.
/// </summary>
public sealed class CssRuleSet
{
    private readonly FrozenDictionary<string, List<CssRule>> _byTag;
    private readonly FrozenDictionary<string, List<CssRule>> _byClass;
    private readonly FrozenDictionary<string, List<CssRule>> _byId;
    private readonly List<CssRule> _universal;

    private CssRuleSet(
        FrozenDictionary<string, List<CssRule>> byTag,
        FrozenDictionary<string, List<CssRule>> byClass,
        FrozenDictionary<string, List<CssRule>> byId,
        List<CssRule> universal)
    {
        _byTag = byTag;
        _byClass = byClass;
        _byId = byId;
        _universal = universal;
    }

    /// <summary>
    /// Builds the index. Every rule is filed under each tag, class and id its selectors
    /// mention; rules with a bare <c>*</c> compound are always candidates.
    /// </summary>
    public static CssRuleSet Create(IReadOnlyList<CssRule> rules)
    {
        var byTag = new Dictionary<string, List<CssRule>>(StringComparer.OrdinalIgnoreCase);
        var byClass = new Dictionary<string, List<CssRule>>(StringComparer.OrdinalIgnoreCase);
        var byId = new Dictionary<string, List<CssRule>>(StringComparer.OrdinalIgnoreCase);
        var universal = new List<CssRule>();

        for (var order = 0; order < rules.Count; order++)
        {
            var rule = rules[order];
            rule.SourceOrder = order;

            var filedTag = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var filedClass = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var filedId = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var isUniversal = false;

            foreach (var selector in rule.Selectors)
            {
                foreach (var compound in selector.Compounds)
                {
                    if (compound.IsUniversal)
                    {
                        isUniversal = true;
                        continue;
                    }
                    if (compound.Tag is not null && filedTag.Add(compound.Tag))
                        AddToList(byTag, compound.Tag, rule);
                    foreach (var className in compound.Classes)
                    {
                        if (filedClass.Add(className))
                            AddToList(byClass, className, rule);
                    }
                    if (compound.Id is not null && filedId.Add(compound.Id))
                        AddToList(byId, compound.Id, rule);
                }
            }

            if (isUniversal)
                universal.Add(rule);
        }

        return new CssRuleSet(
            byTag.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
            byClass.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
            byId.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
            universal);
    }

    private static void AddToList(Dictionary<string, List<CssRule>> index, string key, CssRule rule)
    {
        if (!index.TryGetValue(key, out var list))
            index[key] = list = new List<CssRule>();
        list.Add(rule);
    }

    /// <summary>
    /// Returns the rules that match the element, ordered so the winner is applied last:
    /// ascending specificity, then ascending source order.
    /// </summary>
    public IReadOnlyList<CssRule> Match(IHtmlElement element)
    {
        var candidates = new List<CssRule>();
        var seen = new HashSet<CssRule>();

        CollectBucket(_byTag, element.TagName, candidates, seen);
        var className = element.ClassName;
        if (!string.IsNullOrEmpty(className))
        {
            foreach (var part in className.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                CollectBucket(_byClass, part, candidates, seen);
        }
        var id = element.GetAttribute("id");
        if (!string.IsNullOrEmpty(id))
            CollectBucket(_byId, id, candidates, seen);
        foreach (var rule in _universal)
        {
            if (seen.Add(rule))
                candidates.Add(rule);
        }

        var matched = new List<(int Specificity, CssRule Rule)>();
        foreach (var rule in candidates)
        {
            var specificity = rule.MatchingSpecificity(element);
            if (specificity is not null)
                matched.Add((specificity.Value, rule));
        }

        matched.Sort(static (a, b) =>
        {
            var bySpecificity = a.Specificity.CompareTo(b.Specificity);
            return bySpecificity != 0 ? bySpecificity : a.Rule.SourceOrder.CompareTo(b.Rule.SourceOrder);
        });

        return matched.Select(m => m.Rule).ToList();
    }

    private static void CollectBucket(FrozenDictionary<string, List<CssRule>> index, string? key, List<CssRule> candidates, HashSet<CssRule> seen)
    {
        if (string.IsNullOrEmpty(key) || !index.TryGetValue(key, out var list))
            return;
        foreach (var rule in list)
        {
            if (seen.Add(rule))
                candidates.Add(rule);
        }
    }
}

/// <summary>
/// One compound selector (the parts between spaces), e.g. the <c>td.cta</c> in
/// <c>table td.cta</c>: an optional tag, id and class list combined on one element.
/// Pseudo-classes are stripped before parsing, so <c>a:hover</c> counts as <c>a</c>.
/// </summary>
public sealed class CssCompound
{
    public string? Tag { get; }
    public string? Id { get; }
    public IReadOnlyList<string> Classes { get; }

    /// <summary>True for the bare universal selector <c>*</c>.</summary>
    public bool IsUniversal => Tag is null && Id is null && Classes.Count == 0;

    internal CssCompound(string? tag, string? id, IReadOnlyList<string> classes)
    {
        Tag = tag;
        Id = id;
        Classes = classes;
    }

    /// <summary>
    /// Checks the compound against one element: its tag, id and class list must all
    /// satisfy what the compound requires.
    /// </summary>
    public bool Matches(IHtmlElement element)
    {
        if (Tag is not null && !Tag.Equals(element.TagName, StringComparison.OrdinalIgnoreCase))
            return false;

        if (Id is not null && !Id.Equals(element.GetAttribute("id"), StringComparison.OrdinalIgnoreCase))
            return false;

        if (Classes.Count > 0)
        {
            var className = element.ClassName;
            foreach (var required in Classes)
            {
                var found = false;
                if (!string.IsNullOrEmpty(className))
                {
                    foreach (var part in className.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (required.Equals(part, StringComparison.OrdinalIgnoreCase))
                        {
                            found = true;
                            break;
                        }
                    }
                }
                if (!found)
                    return false;
            }
        }

        return true;
    }
}

/// <summary>
/// A CSS selector: space-separated compounds (the descendant combinator), checked
/// right-to-left against the element and its ancestor chain. Pseudo-classes are
/// stripped; attribute selectors and the <c>&gt;</c>/<c>+</c>/<c>~</c> combinators are
/// not supported and parse to null, so such rules never apply.
/// </summary>
public sealed class CssSelector
{
    public IReadOnlyList<CssCompound> Compounds { get; }

    /// <summary>CSS specificity: id = 100, class = 10, tag = 1, summed over all compounds.</summary>
    public int Specificity { get; }

    internal CssSelector(IReadOnlyList<CssCompound> compounds, int specificity)
    {
        Compounds = compounds;
        Specificity = specificity;
    }

    /// <summary>
    /// Parses one selector (without the list commas). Returns null when any compound is
    /// unsupported (attribute selector, non-descendant combinator, malformed part).
    /// </summary>
    internal static CssSelector? Parse(string text)
    {
        var compounds = new List<CssCompound>();
        var specificity = 0;

        foreach (var part in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var compound = ParseCompound(part);
            if (compound is null)
                return null;
            compounds.Add(compound);

            if (compound.Id is not null) specificity += 100;
            specificity += compound.Classes.Count * 10;
            if (compound.Tag is not null) specificity += 1;
        }

        return compounds.Count == 0 ? null : new CssSelector(compounds, specificity);
    }

    /// <summary>
    /// Parses one compound: a run of <c>*</c>, <c>tag</c>, <c>#id</c> and <c>.class</c>
    /// parts in any order, with pseudo-classes (<c>:hover</c>, <c>::before</c>, with or
    /// without a <c>(...)</c> argument) stripped. Anything else makes it unsupported.
    /// </summary>
    private static CssCompound? ParseCompound(string text)
    {
        string? tag = null;
        string? id = null;
        List<string>? classes = null;
        var sawPart = false;
        var i = 0;

        while (i < text.Length)
        {
            var c = text[i];
            if (c == '*')
            {
                i++;
                sawPart = true;
            }
            else if (c == '#')
            {
                i++;
                var start = i;
                while (i < text.Length && IsNameChar(text[i]))
                    i++;
                if (id is not null || i == start)
                    return null;
                id = text[start..i];
                sawPart = true;
            }
            else if (c == '.')
            {
                i++;
                var start = i;
                while (i < text.Length && IsNameChar(text[i]))
                    i++;
                if (i == start)
                    return null;
                (classes ??= []).Add(text[start..i].ToLowerInvariant());
                sawPart = true;
            }
            else if (c == ':')
            {
                // Pseudo-class/element: strip the name and any (...) argument.
                i++;
                if (i < text.Length && text[i] == ':')
                    i++;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '_'))
                    i++;
                if (i < text.Length && text[i] == '(')
                {
                    var depth = 1;
                    i++;
                    while (i < text.Length && depth > 0)
                    {
                        if (text[i] == '(') depth++;
                        else if (text[i] == ')') depth--;
                        i++;
                    }
                }
            }
            else if (c == '[' || c == '>' || c == '+' || c == '~')
            {
                // Attribute selectors and non-descendant combinators are not supported.
                return null;
            }
            else if (char.IsLetter(c))
            {
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '-'))
                    i++;
                if (tag is not null)
                    return null; // two tag names in one compound: malformed
                tag = text[start..i].ToLowerInvariant();
                sawPart = true;
            }
            else
            {
                return null; // unexpected character
            }
        }

        return sawPart ? new CssCompound(tag, id, classes ?? []) : null;
    }

    private static bool IsNameChar(char c) => char.IsLetterOrDigit(c) || c == '-' || c == '_';

    /// <summary>
    /// Checks the selector against an element: the rightmost compound must match the
    /// element and each remaining compound must match an ancestor, nearest first.
    /// </summary>
    public bool Matches(IHtmlElement element)
    {
        var index = Compounds.Count - 1;
        IHtmlElement? current = element;

        while (index >= 0)
        {
            if (current is null || !Compounds[index].Matches(current))
                return false;
            current = current.ParentElement as IHtmlElement;
            index--;
        }

        return true;
    }
}