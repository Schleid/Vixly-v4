using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsCustomerTermsDomainTests.cs
//
// PURPOSE:
// Proves the company's terms and privacy notice for its customers (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - A draft is published only with English written and no open point
// - A published version never changes; it takes effect on its date
// - An acceptance records the exact text shown, in the language shown
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsCustomerTermsDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 25, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Actor = Guid.NewGuid();

    [Theory]
    [InlineData("")]
    [InlineData("a version name far too long to keep")]
    [InlineData("2026<12>")]
    public void Version_IsAShortPlainLabel(string version) =>
        Assert.Equal(OperationsCustomerTermsErrors.VersionInvalid,
            Assert.Throws<DomainException>(() => OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.Terms, version, Actor, Now)).Error);

    [Fact]
    public void Publish_NeedsEnglish_AndNoOpenPoint_ThenNeverChanges()
    {
        OperationsCustomerTermsDocument terms = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.Terms, "2026.12", Actor, Now);
        Assert.True(terms.NeedsAcceptance);
        terms.ChangeText("fr", "Conditions", null, Now);
        Assert.Equal(OperationsCustomerTermsErrors.EnglishRequired, Assert.Throws<DomainException>(() => terms.Publish(Actor, Now)).Error);
        terms.ChangeText("en", "Liability up to [[ amount ]]", "New", Now);
        Assert.Equal(OperationsCustomerTermsErrors.MarkersLeft, Assert.Throws<DomainException>(() => terms.Publish(Actor, Now)).Error);
        terms.ChangeText("en", "Liability up to 100 USD", "New", Now);
        terms.ChangeDraft("2026.12", true, Now.AddDays(10), Now);
        terms.Publish(Actor, Now);

        Assert.False(terms.IsInEffect(Now));
        Assert.True(terms.IsInEffect(Now.AddDays(10)));
        Assert.Equal(OperationsCustomerTermsErrors.NotDraft, Assert.Throws<DomainException>(() => terms.ChangeText("en", "Changed", null, Now)).Error);
        Assert.Equal(OperationsCustomerTermsErrors.NotDraft, Assert.Throws<DomainException>(() => terms.Publish(Actor, Now)).Error);
    }

    [Fact]
    public void Reader_SeesTheirLanguage_OrEnglish_AndAcceptsTheExactText()
    {
        OperationsCustomerTermsDocument terms = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.Terms, "1", Actor, Now);
        terms.ChangeText("en", "English text", null, Now);
        terms.ChangeText("fr", "Texte français", null, Now);
        Assert.Throws<DomainException>(() => OperationsCustomerTermsAcceptance.Online(Tenant, Guid.NewGuid(), terms, "fr", true, null, null, Now));
        terms.Publish(Actor, Now);

        Assert.Equal(("fr", "Texte français"), (terms.Shown("fr-CA"), terms.Body("fr-CA")));
        Assert.Equal(("en", "English text"), (terms.Shown("es"), terms.Body("es")));
        Assert.Equal("en", terms.Shown("xx"));

        OperationsCustomerTermsAcceptance accepted = OperationsCustomerTermsAcceptance.Online(Tenant, Guid.NewGuid(), terms, "es", false, "203.0.113.9", new string('a', 900), Now);
        Assert.Equal(("en", terms.Sha256("en"), OperationsCustomerTermsSource.SignIn, "1"), (accepted.Language, accepted.Sha256, accepted.Source, accepted.Version));
        Assert.Equal(OperationsCustomerTermsLimits.UserAgentMaxLength, accepted.UserAgent!.Length);
        Assert.NotEqual(terms.Sha256("fr"), terms.Sha256("en"));
    }

    [Fact]
    public void PrivacyNotice_IsNeverAccepted()
    {
        OperationsCustomerTermsDocument privacy = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.Privacy, "1", Actor, Now);
        privacy.ChangeDraft("1", true, null, Now);
        privacy.ChangeText("en", "We keep your data safe.", null, Now);
        privacy.Publish(Actor, Now);

        Assert.False(privacy.NeedsAcceptance);
        Assert.Throws<DomainException>(() => OperationsCustomerTermsAcceptance.Online(Tenant, Guid.NewGuid(), privacy, "en", true, null, null, Now));
    }
}
