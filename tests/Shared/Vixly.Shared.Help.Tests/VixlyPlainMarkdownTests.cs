namespace Vixly.Shared.Help.Tests;

// =========================================================
// FILE: VixlyPlainMarkdownTests.cs
//
// PURPOSE:
// Proves text a company writes is shown safely (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Raw HTML is shown as text; only safe links keep their address; pictures are dropped
//
// IMPORTANT NOTES:
// - No plane implementation dependencies
// =========================================================
public sealed class VixlyPlainMarkdownTests
{
    [Fact]
    public void Markup_ScriptsAndStrangeLinks_AreShownAsText()
    {
        string html = VixlyPlainMarkdown.Render("## Terms\n\n<script>alert(1)</script> [a](javascript:alert(1)) [b](https://example.com) [c](//evil.test) "
            + "[d](mailto:help@example.com) [e](/en/contact) ![f](https://example.com/f.png) <https://ok.test> <javascript:alert(2)>");

        Assert.Contains("<h2", html, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", html, StringComparison.Ordinal);
        Assert.Contains("javascript:alert(2)</p>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"javascript", html, StringComparison.Ordinal);
        Assert.DoesNotContain("evil.test\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<img", html, StringComparison.Ordinal);
        Assert.Contains("href=\"https://example.com\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"mailto:help@example.com\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/en/contact\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"https://ok.test\"", html, StringComparison.Ordinal);
    }
}
