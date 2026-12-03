using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Vixly.Platform.Web.Features.Help;
using Vixly.Shared.Help;

namespace Vixly.ControlHelpCapture;

// =========================================================
// FILE: CaptureExport.cs
// PURPOSE:
// Exports readable help and checks fictional render states.
// RESPONSIBILITIES:
// - Keep text review possible without browser automation.
// IMPORTANT NOTES:
// - HTML rendering is not a screenshot or a live walkthrough.
// =========================================================
public static class CaptureExport
{
    public static async Task WriteAsync(string root, IServiceProvider services)
    {
        PlatformHelpCatalogue help = new();
        foreach (string language in new[] { "en", "fr", "es" })
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            string folder = Path.Combine(root, "docs/help/control-preview", language);
            Directory.CreateDirectory(folder);
            var articles = help.Catalogue.Visible(language, new([], [], superUser: true));
            string index = "<h1>Control help</h1><ul>";
            foreach (var article in articles)
            {
                index += "<li><a href=\"" + article.Metadata.Slug + ".html\">" + WebUtility.HtmlEncode(article.Metadata.Title) + "</a></li>";
                string html = Regex.Replace(article.Html, "href=\"/help/([a-z0-9-]+)\"", "href=\"$1.html\"")
                    .Replace("/help/media/", "../../../../src/Platform/Vixly.Platform.Web/wwwroot/help/media/", StringComparison.Ordinal);
                File.WriteAllText(Path.Combine(folder, article.Metadata.Slug + ".html"), Page(language, "<p><a href=\"index.html\">Control help</a></p><h1>" + WebUtility.HtmlEncode(article.Metadata.Title) + "</h1>" + html));
            }
            File.WriteAllText(Path.Combine(folder, "index.html"), Page(language, index + "</ul>"));
            await using AsyncServiceScope scope = services.CreateAsyncScope();
            await using HtmlRenderer renderer = new(scope.ServiceProvider, scope.ServiceProvider.GetRequiredService<ILoggerFactory>());
            foreach (string scene in new[] { "subscription", "licences", "device" })
            {
                var sample = CaptureData.Scene(scene);
                string markup = await renderer.Dispatcher.InvokeAsync(async () =>
                    (await renderer.RenderComponentAsync<CapturePage>(ParameterView.FromDictionary(new Dictionary<string, object?>
                    { ["Component"] = sample.Component, ["Parameters"] = sample.Parameters }))).ToHtmlString());
                if (Regex.IsMatch(WebUtility.HtmlDecode(markup), @">ui\.[a-z_]+\.")) throw new InvalidOperationException("Untranslated capture: " + language + "/" + scene);
                string preview = Path.Combine(root, "artifacts/licensing-help/control-preview", language);
                Directory.CreateDirectory(preview);
                File.WriteAllText(Path.Combine(preview, scene + ".html"), markup);
            }
        }
        Console.WriteLine("Exported Control help and rendered 9 fictional component states; browser screenshots remain a separate check.");
    }

    private static string Page(string language, string content) => "<!doctype html><html lang=\"" + language + "\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><style>body{font:16px/1.6 system-ui;color:#163047;margin:32px auto;padding:16px;max-width:900px}img{max-width:100%;height:auto}a{color:#075ca8}h1,h2{line-height:1.3}</style></head><body><main>" + content + "</main></body></html>";
}
