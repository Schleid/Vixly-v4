using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Vixly.Shared.Help;

// =========================================================
// FILE: VixlyPlainMarkdown.cs
//
// PURPOSE:
// Renders text a company writes itself, such as its terms and privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Turn Markdown into HTML with no raw HTML, no pictures and only safe links
//
// IMPORTANT NOTES:
// - Raw HTML is shown as text, never run
// - A link keeps its address only for https, http, mailto, tel or an address on the same site; any other becomes plain text
// - Pictures are dropped: their description stays as text
// =========================================================
public static class VixlyPlainMarkdown
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().DisableHtml().UsePipeTables().UseAutoIdentifiers().Build();

    public static string Render(string? body)
    {
        MarkdownDocument document = Markdown.Parse(body ?? string.Empty, Pipeline);

        foreach (LinkInline link in document.Descendants<LinkInline>().ToList())
        {
            if (link.IsImage || !Allowed(link.Url))
            {
                Unwrap(link);
            }
        }

        foreach (AutolinkInline link in document.Descendants<AutolinkInline>().ToList())
        {
            if (!Allowed(link.IsEmail ? "mailto:" + link.Url : link.Url))
            {
                link.ReplaceBy(new LiteralInline(link.Url));
            }
        }

        using StringWriter writer = new();
        Markdig.Renderers.HtmlRenderer renderer = new(writer);
        Pipeline.Setup(renderer);
        renderer.Render(document);
        return writer.ToString();
    }

    public static bool Allowed(string? url)
    {
        string address = (url ?? string.Empty).Trim();

        if (address.Length == 0)
        {
            return false;
        }

        if (address.StartsWith('/'))
        {
            return !address.StartsWith("//", StringComparison.Ordinal) && !address.StartsWith("/\\", StringComparison.Ordinal);
        }

        return Uri.TryCreate(address, UriKind.Absolute, out Uri? uri)
            && uri.Scheme is "https" or "http" or "mailto" or "tel";
    }

    private static void Unwrap(LinkInline link)
    {
        ContainerInline? parent = link.Parent;

        if (parent is null)
        {
            return;
        }

        Inline? child = link.FirstChild;

        while (child is not null)
        {
            Inline? next = child.NextSibling;
            child.Remove();
            link.InsertBefore(child);
            child = next;
        }

        link.Remove();
    }
}
