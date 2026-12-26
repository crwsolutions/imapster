using Imapster.HtmlViewer;
using System.Text;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Tests for <see cref="HtmlTextExtractor.ToPlainText"/>, proving the HTML to plain text
/// extraction works and shrinks the payload for AI classification input.
/// </summary>
public class HtmlTextExtractorTests
{
    [Fact]
    public void ToPlainText_ExtractsInlineTextAndDropsLinkTarget()
    {
        var html = "This a sample <strong>paragraph</strong> from " +
                   "<a href=\"http://test.com\">my site</a>";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("paragraph", text);
        Assert.Contains("my site", text);
        Assert.DoesNotContain("<strong>", text);
        Assert.DoesNotContain("<a ", text);
        Assert.DoesNotContain("http://test.com", text);
    }

    [Fact]
    public void ToPlainText_PutsListItemsOnSeparateLines()
    {
        var html = "<ul><li>One</li><li>Two</li></ul>";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("One", text);
        Assert.Contains("Two", text);
        Assert.DoesNotContain("<li>", text);
        Assert.DoesNotContain("<ul>", text);
        Assert.NotEqual("OneTwo", text.Replace(" ", string.Empty));
    }

    [Fact]
    public void ToPlainText_RemovesHiddenPreheader()
    {
        var html = "<span style=\"display:none\">secret preheader text</span>" +
                   "<span hidden>also hidden</span>" +
                   "<p>Visible</p>";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("Visible", text);
        Assert.DoesNotContain("secret preheader text", text);
        Assert.DoesNotContain("also hidden", text);
    }

    [Fact]
    public void ToPlainText_RemovesScriptsAndStyles()
    {
        var html = "<script>track(1)</script>" +
                   "<style>p { color: red; }</style>" +
                   "<p style=\"color:red\">Body</p>";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("Body", text);
        Assert.DoesNotContain("track(1)", text);
        Assert.DoesNotContain("color", text);
    }

    [Fact]
    public void ToPlainText_DropsPresentationalMarkup()
    {
        var html = "<div><span><font color=\"#000\">bold</font> and " +
                   "<span style=\"font-style:italic\">italic</span></span></div>";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("bold", text);
        Assert.Contains("italic", text);
        Assert.DoesNotContain("font-style", text);
        Assert.DoesNotContain("<font", text);
        Assert.DoesNotContain("<span", text);
    }

    [Fact]
    public void ToPlainText_KeepsTableCellContentReadable()
    {
        var html = "<table><tr><td>" +
                   "<ol><li>First point</li><li>Second point</li></ol>" +
                   "</td><td>Third</td></tr></table>";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("First point", text);
        Assert.Contains("Second point", text);
        Assert.Contains("Third", text);
        Assert.DoesNotContain("<ol", text);
        Assert.DoesNotContain("<li", text);
    }

    [Fact]
    public void ToPlainText_StripsAttributesAndComments()
    {
        var html = "<p id=\"lead\" data-track=\"1\" class=\"intro\">Content</p><!-- secret comment -->";

        var text = HtmlTextExtractor.ToPlainText(html);

        Assert.Contains("Content", text);
        Assert.DoesNotContain("data-track", text);
        Assert.DoesNotContain("id=", text);
        Assert.DoesNotContain("class=", text);
        Assert.DoesNotContain("secret comment", text);
    }

    [Fact]
    public void ToPlainText_ShrinksLargeHtmlPayload()
    {
        var html = BuildLargeEmailHtml();

        var text = HtmlTextExtractor.ToPlainText(html);

        var beforeBytes = Encoding.UTF8.GetByteCount(html);
        var afterBytes = Encoding.UTF8.GetByteCount(text);

        Assert.True(beforeBytes >= 4096, $"test fixture should be >= 4KB, was {beforeBytes}");
        Assert.True(afterBytes < beforeBytes,
            $"expected plain text ({afterBytes} bytes) to be smaller than html ({beforeBytes} bytes)");
        Assert.Contains("Real order confirmation", text);
    }

    [Fact]
    public void ToPlainText_ReturnsEmptyForNullOrWhitespace()
    {
        Assert.Equal(string.Empty, HtmlTextExtractor.ToPlainText(null!));
        Assert.Equal(string.Empty, HtmlTextExtractor.ToPlainText("   "));
        Assert.Equal(string.Empty, HtmlTextExtractor.ToPlainText(""));
    }

    private static string BuildLargeEmailHtml()
    {
        var noise = new StringBuilder();
        for (var i = 0; i < 40; i++)
        {
            noise.Append("<p id=\"p\" data-track=\"")
                 .Append(i)
                 .Append("\" class=\"promo\" style=\"color:#112233; font-family:Arial; margin:10px 0; line-height:1.5;\">")
                 .Append("Promotional filler line ")
                 .Append(i)
                 .Append(" about discounts, sales, events and limited time offers. ")
                 .Append("Shop now and save more with our exclusive bundle deals. </p>");
        }

        return """
            <html><head>
            <style>
            body { font-family: Arial, sans-serif; margin: 0; padding: 0; }
            .header { background-color: #333; color: #fff; padding: 20px; }
            .footer { font-size: 10px; color: #999; padding: 15px; }
            .promo { background-color: #ffe; border: 1px solid #ff0; padding: 10px; }
            </style>
            </head>
            <body>
            <span style="display:none; font-size:1px; color:transparent;">preheader spam text</span>
            <script>console.log('tracking');</script>
            <div class="header"><h1>Order confirmation</h1></div>
            __NOISE__
            <p>Real order confirmation for your purchase.</p>
            <div class="footer">You received this email because you signed up.</div>
            </body></html>
            """.Replace("__NOISE__", noise.ToString());
    }
}