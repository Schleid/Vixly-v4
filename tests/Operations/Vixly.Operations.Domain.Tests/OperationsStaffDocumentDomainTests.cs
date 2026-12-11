using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsStaffDocumentDomainTests.cs
//
// PURPOSE:
// Proves the rules of the staff notice and the partner agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Only a published staff kind in effect is read or accepted, with the exact text\x27s fingerprint
// - A staff kind never emails customers
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class OperationsStaffDocumentDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Owner = Guid.NewGuid();

    [Fact]
    public void Agreement_AcceptedOnlyOncePublished_WithTheFingerprintOfTheTextShown()
    {
        OperationsCustomerTermsDocument agreement = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.PartnerAgreement, "1", Owner, Now);
        agreement.ChangeText("en", "Keep it confidential.", null, Now);
        agreement.ChangeText("fr", "Gardez-le confidentiel.", null, Now);
        Assert.True(agreement.IsForStaff);

        Assert.Equal("ops.customer_terms.not_in_effect",
            Assert.Throws<DomainException>(() => OperationsStaffDocumentAcceptance.Record(Tenant, Guid.NewGuid(), agreement, "fr", null, null, Now)).Error.Code);

        agreement.Publish(Owner, Now, emailCustomers: true);
        Assert.False(agreement.EmailCustomers);

        OperationsStaffDocumentAcceptance accepted = OperationsStaffDocumentAcceptance.Record(Tenant, Guid.NewGuid(), agreement, "fr", "203.0.113.9", "Browser", Now);
        Assert.Equal(("fr", agreement.Sha256("fr"), OperationsCustomerTermsKind.PartnerAgreement), (accepted.Language, accepted.Sha256, accepted.Kind));
        Assert.Equal("en", OperationsStaffDocumentAcceptance.Record(Tenant, Guid.NewGuid(), agreement, "es", null, null, Now).Language);
    }

    [Fact]
    public void CustomerTerms_AreNeverReadAsAStaffDocument()
    {
        OperationsCustomerTermsDocument terms = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.Terms, "1", Owner, Now);
        terms.ChangeText("en", "Terms.", null, Now);
        terms.Publish(Owner, Now, emailCustomers: true);

        Assert.False(terms.IsForStaff);
        Assert.True(terms.EmailCustomers);
        Assert.Throws<DomainException>(() => OperationsStaffDocumentAcceptance.Record(Tenant, Guid.NewGuid(), terms, "en", null, null, Now));
    }
}
