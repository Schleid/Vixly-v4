using System.Net;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Resources;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Web.Features.Help;
using Vixly.Shared.Help;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureReviewExport.cs
// PURPOSE:
// Exports a portable review copy of the actual help catalogue.
// RESPONSIBILITIES:
// - Make every article and its local illustrations easy to find.
// IMPORTANT NOTES:
// - Fictional fully allowed reader; no app access or live records.
// - This review copy does not replace the signed-in help routes.
// =========================================================
public static class CaptureReviewExport
{
    public static void Write(string root, OperationsHelpCatalogue help)
    {
        HelpReader reader = new(OperationsPermissions.All,
            ["partner_agents", "text_messages", "tenant_api", "website_theme", "website_content", "training_data", "owner_or_admin"]);
        ResourceManager labels = new(typeof(Vixly.Operations.Resources.OperationsText));
        foreach (string language in new[] { "en", "fr", "es" })
        {
            string folder = Path.Combine(root, "docs/help/operations-preview", language);
            Directory.CreateDirectory(folder);
            var articles = help.Catalogue.Visible(language, reader);
            string home = language switch { "fr" => "Aide des opérations", "es" => "Ayuda de operaciones", _ => "Operations help" };
            string note = language switch
            {
                "fr" => "Copie locale de relecture avec une entreprise fictive. Tous les sujets sont affichés ; dans l’application, ils dépendent de votre accès. Les liens de travail nécessitent l’application en cours d’exécution.",
                "es" => "Copia local de revisión con una empresa ficticia. Se muestran todos los temas; en la aplicación dependen de su acceso. Los enlaces de trabajo requieren la aplicación en ejecución.",
                _ => "Local review copy with a fictional company. All topics are shown; the application filters them by your access. Work links require the running application."
            };
            string index = "<p>" + WebUtility.HtmlEncode(note) + "</p>";
            foreach (string section in OperationsHelpCatalogue.Sections)
            {
                var items = articles.Where(a => a.Metadata.Section == section).OrderBy(a => a.Metadata.Order).ToArray();
                if (items.Length == 0) continue;
                string heading = labels.GetString("ui.help.section." + section, CultureInfo.GetCultureInfo(language)) ?? section;
                index += "<section><h2>" + WebUtility.HtmlEncode(heading) + "</h2><ul>";
                foreach (var article in items)
                    index += "<li><a href=\"" + article.Metadata.Slug + ".html\">" + WebUtility.HtmlEncode(article.Metadata.Title) + "</a><p>" + WebUtility.HtmlEncode(article.Metadata.Summary) + "</p></li>";
                index += "</ul></section>";
            }
            File.WriteAllText(Path.Combine(folder, "index.html"), Page(language, home, index));
            foreach (var article in articles)
            {
                string html = HelpRenderer.ReplaceTokens(article.Html, new Dictionary<string, string>
                {
                    ["brandName"] = "Bluewater Shipping", ["portalAddress"] = "https://bluewater-shipping.example/customer"
                });
                html = html.Replace("/help/media/", "../../../../src/Operations/Vixly.Operations.Web/wwwroot/help/media/", StringComparison.Ordinal);
                html = Regex.Replace(html, "href=\"/staff/help/([a-z0-9-]+)\"", "href=\"$1.html\"");
                html = html.Replace("href=\"/staff/help\"", "href=\"index.html\"", StringComparison.Ordinal);
                File.WriteAllText(Path.Combine(folder, article.Metadata.Slug + ".html"),
                    Page(language, article.Metadata.Title, "<nav><a href=\"index.html\">" + home + "</a></nav><p class=\"notice\">" + WebUtility.HtmlEncode(note) + "</p>" + html));
            }
        }
    }

    private static string Page(string language, string title, string body) =>
        "<!doctype html><html lang=\"" + language + "\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">"
        + "<title>" + WebUtility.HtmlEncode(title) + "</title><style>body{font:17px/1.65 system-ui,sans-serif;color:#14243b;background:#f5f7fb;margin:0}main{max-width:940px;margin:24px auto;padding:32px;background:white;border-radius:12px}h1{line-height:1.2}h2{margin-top:2em}a{color:#1253a4}img{display:block;max-width:100%;height:auto;border:1px solid #d7e0ec;border-radius:8px}li{margin:.7em 0}li p{margin:.2em 0;color:#526074}.notice{padding:12px;background:#edf4ff;font-size:14px}table{display:block;overflow:auto}@media(max-width:600px){main{margin:0;padding:18px}}</style>"
        + "<main><h1>" + WebUtility.HtmlEncode(title) + "</h1>" + body + "</main></html>";
}
