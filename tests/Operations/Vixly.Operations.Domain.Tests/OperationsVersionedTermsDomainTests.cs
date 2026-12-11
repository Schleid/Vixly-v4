using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsVersionedTermsDomainTests.cs
//
// PURPOSE:
// Proves the rules of the Zelle terms and the waybill conditions as versioned documents (owner, 2026-12-03, legal package 7b).
//
// RESPONSIBILITIES:
// - The Zelle terms take effect when published and stay short; the waybill conditions follow the transport mode
// - Neither is emailed to customers
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class OperationsVersionedTermsDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Owner = Guid.NewGuid();

    [Fact]
    public void ZelleTerms_TakeEffectWhenPublished_AndAreNeverEmailed()
    {
        OperationsCustomerTermsDocument zelle = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.ZelleTerms, "2", Owner, Now);
        zelle.ChangeDraft("2", false, Now.AddDays(30), Now);
        zelle.ChangeText("en", "Write the invoice number in the memo.", null, Now);
        zelle.Publish(Owner, Now, emailCustomers: true);

        Assert.Equal(Now, zelle.EffectiveUtc);
        Assert.False(zelle.EmailCustomers);
        Assert.True(zelle.IsShortText);
    }

    [Fact]
    public void ShortTexts_AreRefusedWhenTooLong()
    {
        OperationsCustomerTermsDocument waybill = OperationsCustomerTermsDocument.CreateDraft(Tenant, OperationsCustomerTermsKind.WaybillOcean, "1", Owner, Now);
        waybill.ChangeText("en", new string('a', OperationsCustomerTermsLimits.WaybillBodyMaxLength + 1), null, Now);

        Assert.Equal("ops.customer_terms.short_text_too_long", Assert.Throws<DomainException>(() => waybill.Publish(Owner, Now)).Error.Code);
    }

    [Fact]
    public void Waybill_FollowsTheTransportMode()
    {
        Assert.Equal(OperationsCustomerTermsKind.WaybillAir, OperationsCustomerTermsDocument.WaybillFor(OperationsTransportMode.Air));
        Assert.Equal(OperationsCustomerTermsKind.WaybillOcean, OperationsCustomerTermsDocument.WaybillFor(OperationsTransportMode.Ocean));
        Assert.Equal(OperationsCustomerTermsKind.WaybillGround, OperationsCustomerTermsDocument.WaybillFor(OperationsTransportMode.Ground));
    }
}
