using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using Vixly.Operations.Web.Features.Help;
using Vixly.Shared.Help;
using Vixly.Operations.Domain.Access;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsHelpContentTests.cs
// PURPOSE:
// Checks localized published instructions against their sources.
// RESPONSIBILITIES:
// - Verify exact labels, source paths, length and company branding.
// IMPORTANT NOTES:
// - Translation review is still a human publication task.
// =========================================================
public sealed class OperationsHelpContentTests
{
    [Theory]
    [InlineData("en")][InlineData("fr")][InlineData("es")]
    public void ArticlesUseRealLabelsAndSources(string language)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "AGENTS.md"))) directory = directory.Parent;
        Assert.NotNull(directory);
        string root = directory.FullName;
        string suffix = language == "en" ? "" : "." + language;
        HashSet<string> labels = XDocument.Load(Path.Combine(root, $"src/Operations/Vixly.Operations.Resources/OperationsText{suffix}.resx"))
            .Descendants("data").Select(element => element.Element("value")?.Value ?? "").ToHashSet(StringComparer.Ordinal);
        OperationsHelpCatalogue help = OperationsHelpTestCatalogue.Create();
        IReadOnlyList<HelpArticle> articles = help.Catalogue.Visible(language, new(OperationsPermissions.All,
            ["partner_agents", "text_messages", "tenant_api", "website_theme", "website_content", "training_data", "owner_or_admin"]));
        // Every article file is published; none is hidden by the catalogue.
        int files = Directory.GetFiles(Path.Combine(root, "src/Operations/Vixly.Operations.Resources/Help", language), "*.md", SearchOption.AllDirectories).Length;
        Assert.Equal(files, articles.Count);
        string media = Path.Combine(root, "src/Operations/Vixly.Operations.Web/wwwroot/help/media/operations-v2");
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(media, "manifest.json")));
        foreach (HelpArticle article in articles)
        {
            Assert.Contains("{brandName}", article.Body);
            Assert.DoesNotContain("{brandName}", article.Metadata.Summary);
            Assert.DoesNotContain("Vixly", article.Body, StringComparison.OrdinalIgnoreCase);
            Assert.Contains($"/help/media/operations-v2/{language}-{article.Metadata.Slug}.png", article.Body);
            foreach (Match image in Regex.Matches(article.Body, @"!\[[^\]]*\]\((/help/media/operations-v2/([^\s)]+))\)"))
            {
                string file = image.Groups[2].Value;
                Assert.StartsWith(language + "-", file);
                JsonElement provenance = Assert.Single(manifest.RootElement.GetProperty("images").EnumerateArray(),
                    item => item.GetProperty("file").GetString() == file);
                Assert.Equal(language, provenance.GetProperty("language").GetString());
                Assert.Equal("build/OperationsHelpCapture", provenance.GetProperty("fixture").GetString());
                byte[] bytes = File.ReadAllBytes(Path.Combine(media, file));
                Assert.Equal("89504E470D0A1A0A", Convert.ToHexString(bytes.AsSpan(0, 8)));
                Assert.Equal(provenance.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
            }
            Assert.InRange(article.Body.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length, 150, 600);
            foreach (Match match in Regex.Matches(article.Body, @"\*\*(.*?)\*\*"))
                Assert.Contains(match.Groups[1].Value, labels);
            foreach (string source in article.Metadata.Sources) Assert.True(File.Exists(Path.Combine(root, source)), source);
        }
    }
}
