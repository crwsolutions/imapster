using System.Diagnostics;
using System.Text;
using AngleSharp;
using AngleSharp.Dom;

// Disambiguate from Microsoft.Maui.IElement (implicit usings in the MAUI project).
using IElement = AngleSharp.Dom.IElement;
using IText = AngleSharp.Dom.IText;

namespace Imapster.HtmlViewer;

/// <summary>
/// Extracts compact plain text from HTML email bodies for AI classification input.
/// Parses with AngleSharp, drops scripts, stylesheets, comments and hidden
/// preheader text, and emits text with line breaks at block-level boundaries so
/// paragraphs, lists and tables stay readable. Link targets are dropped on purpose:
/// for classification only the anchor text matters and URLs are large payloads.
/// </summary>
public static class HtmlTextExtractor
{
    private static readonly HashSet<string> SkipTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "head", "title", "meta", "link", "base",
        "script", "noscript", "style", "template"
    };

    private static readonly HashSet<string> BlockTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "address", "article", "aside", "blockquote", "center", "dd", "div", "dl", "dt",
        "fieldset", "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6",
        "header", "hr", "li", "main", "nav", "ol", "p", "pre", "section", "table", "tbody",
        "td", "th", "thead", "tr", "ul"
    };

    /// <summary>
    /// Converts an HTML email body to compact plain text. Returns an empty string for
    /// null or whitespace-only input. Emits a single <see cref="Debug.WriteLine"/> line
    /// with the UTF-8 byte count of the input and the extracted output.
    /// </summary>
    public static string ToPlainText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        // AngleSharp parses synchronously, so the task is already completed here.
        var document = BrowsingContext.New(Configuration.Default)
            .OpenAsync(request => request.Content(html))
            .GetAwaiter()
            .GetResult();

        var builder = new StringBuilder(html.Length / 8);
        AppendElement(document.Body ?? document.DocumentElement!, builder);
        var text = Normalize(builder.ToString());

        var beforeBytes = Encoding.UTF8.GetByteCount(html);
        var afterBytes = Encoding.UTF8.GetByteCount(text);
        Debug.WriteLine($"HtmlToText: {beforeBytes} bytes HTML -> {afterBytes} bytes text");

        return text;
    }

    private static void AppendElement(IElement element, StringBuilder builder)
    {
        if (SkipTags.Contains(element.TagName) || IsHidden(element))
        {
            return;
        }

        var isBlock = BlockTags.Contains(element.TagName);
        if (isBlock && !EndsLine(builder))
        {
            builder.Append('\n');
        }

        foreach (var node in element.ChildNodes)
        {
            switch (node)
            {
                case IText text:
                    builder.Append(text.TextContent);
                    break;
                case IElement child:
                    AppendElement(child, builder);
                    break;
            }
        }

        if (element.TagName is "td" or "th")
        {
            builder.Append(" | ");
        }

        if (isBlock)
        {
            builder.Append('\n');
        }
    }

    private static bool IsHidden(IElement element)
    {
        if (element.HasAttribute("hidden"))
        {
            return true;
        }

        var style = element.GetAttribute("style");
        if (string.IsNullOrEmpty(style))
        {
            return false;
        }

        var compact = style.Replace(" ", string.Empty).ToLowerInvariant();
        return compact.Contains("display:none") || compact.Contains("visibility:hidden");
    }

    private static bool EndsLine(StringBuilder builder)
    {
        for (var i = builder.Length - 1; i >= 0; i--)
        {
            var ch = builder[i];
            if (ch is '\n' or ' ' or '\t')
            {
                continue;
            }
            return ch == '\n';
        }

        return true;
    }

    private static string Normalize(string raw)
    {
        var lines = raw.Replace('\r', '\n').Split('\n');
        var result = new StringBuilder(raw.Length / 8);

        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                continue;
            }

            // Collapse runs of spaces/tabs inside the line.
            var collapsed = new StringBuilder(trimmed.Length);
            var inSpace = false;
            foreach (var ch in trimmed)
            {
                if (ch is ' ' or '\t')
                {
                    inSpace = true;
                    continue;
                }
                if (inSpace && collapsed.Length > 0)
                {
                    collapsed.Append(' ');
                }
                inSpace = false;
                collapsed.Append(ch);
            }

            if (result.Length > 0)
            {
                result.Append('\n');
            }
            result.Append(collapsed);
        }

        return result.ToString();
    }
}