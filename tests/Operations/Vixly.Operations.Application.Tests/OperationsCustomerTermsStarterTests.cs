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
}
