using Vixly.Operations.Application.CustomerTerms;

namespace Vixly.Operations.Application.Tests;

// =========================================================
// FILE: OperationsCustomerTermsStarterTests.cs
//
// PURPOSE:
// Proves the starting terms are filled with the company's own details (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - A missing detail becomes an open point the company must decide
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsCustomerTermsStarterTests
{
    [Fact]
    public void StartingText_FillsTheCompanysDetails_AndMarksWhatIsMissing()
    {
        string text = OperationsCustomerTermsStarter.Fill("{company} · {email} · {phone} · {unknown}",
            new Dictionary<string, string?> { ["company"] = "Acme {email}", ["email"] = "help@acme.test", ["phone"] = null });

        Assert.Equal("Acme {email} · help@acme.test · [[ phone ]] · [[ unknown ]]", text);
    }

    // Owner, 2026-12-03 (legal package 7c): every starting text uses only tokens the starter fills, in every language.
    [Fact]
    public void StartingTexts_UseOnlyKnownTokens_InEveryLanguage()
    {
        DirectoryInfo? root = new(AppContext.BaseDirectory);

        while (root is not null && !Directory.Exists(Path.Combine(root.FullName, "src", "Operations")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        string[] files = Directory.GetFiles(Path.Combine(root.FullName, "src", "Operations", "Vixly.Operations.Infrastructure", "CustomerTerms"), "*.md");
        Assert.Equal(0, files.Length % 3);

        foreach (string file in files)
        {
            foreach (System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(file), @"\{([a-z_]+)\}"))
            {
                Assert.Contains(match.Groups[1].Value, OperationsCustomerTermsStarter.Tokens);
            }
        }

        Assert.All(new[] { "en", "fr", "es" }, language => Assert.Contains("{keep_photos}", File.ReadAllText(files.Single(file => file.EndsWith("privacy-" + language + ".md", StringComparison.Ordinal))),
            StringComparison.Ordinal));
    }
}
