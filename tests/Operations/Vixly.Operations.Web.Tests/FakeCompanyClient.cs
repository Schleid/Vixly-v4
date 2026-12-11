using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: FakeCompanyClient.cs
//
// PURPOSE:
// Stands in for Platform's company and billing endpoints in the Operations.Web tests (Slice 1E).
//
// RESPONSIBILITIES:
// - Answer with one company, one open invoice and one PDF
// - Refuse like Platform: owner or admin, and step-up for changes
//
// IMPORTANT NOTES:
// - Tests only
// =========================================================
internal sealed class FakeCompanyClient : IOperationsCompanyClient
{
    public static readonly Guid InvoiceId = Guid.Parse("5d0c1a2b-0000-4000-8000-000000000001");

    public static readonly Guid DocumentId = Guid.Parse("5d0c1a2b-0000-4000-8000-000000000002");

    public List<(OperationsPlatformActor Actor, IReadOnlyList<OperationsCompanyContact> Contacts, string Language, string TimeZone)> Updates { get; } = new();

    public List<(OperationsPlatformActor Actor, OperationsCompanyChangeInput Input)> Changes { get; } = new();

    public List<(OperationsPlatformActor Actor, OperationsCompanyChangeInput Input)> Profiles { get; } = new();

    public OperationsCompanyChange? Change { get; set; }

    public Task<OperationsPlatformCall<OperationsCompany>> GetAsync(OperationsPlatformActor actor, CancellationToken cancellationToken) =>
        Task.FromResult(OperationsPlatformCall<OperationsCompany>.Ok(new OperationsCompany(
            "ACME01",
            new OperationsCompanyDetails("Acme Freight SA", "Acme Freight", "billing@acme.example", "+50922223333", new OperationsCompanyAddress("12 Rue Capois", null, "Port-au-Prince", null, null, "HT")),
            "en",
            "America/Port-au-Prince",
            new[] { new OperationsCompanyContact("owner", "Grace Hopper", "grace@acme.example", null) })));

    public Task<OperationsPlatformCall<bool>> UpdateAsync(OperationsPlatformActor actor, IReadOnlyList<OperationsCompanyContact> contacts, string language, string timeZone, CancellationToken cancellationToken)
    {
        if (Refuse(actor, true) is { } error)
        {
            return Task.FromResult(OperationsPlatformCall<bool>.Refused(error));
        }

        Updates.Add((actor, contacts, language, timeZone));
        return Task.FromResult(OperationsPlatformCall<bool>.Ok(true));
    }

    public Task<OperationsCompanyChange?> GetChangeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken) => Task.FromResult(Change);

    public Task<OperationsPlatformCall<bool>> UpdateProfileAsync(OperationsPlatformActor actor, OperationsCompanyChangeInput input, CancellationToken cancellationToken)
    {
        if (actor.Role != "owner" || !actor.StepUp)
        {
            return Task.FromResult(OperationsPlatformCall<bool>.Refused(actor.Role != "owner" ? OperationsAccessErrors.PermissionRequired : OperationsAccessErrors.StepUpRequired));
        }

        Profiles.Add((actor, input));
        return Task.FromResult(OperationsPlatformCall<bool>.Ok(true));
    }

    public Task<OperationsPlatformCall<bool>> SubmitChangeAsync(OperationsPlatformActor actor, OperationsCompanyChangeInput input, CancellationToken cancellationToken)
    {
        if (actor.Role != "owner" || !actor.StepUp)
        {
            return Task.FromResult(OperationsPlatformCall<bool>.Refused(actor.Role != "owner" ? OperationsAccessErrors.PermissionRequired : OperationsAccessErrors.StepUpRequired));
        }

        if (input.ProofContent is not { Length: > 0 })
        {
            return Task.FromResult(OperationsPlatformCall<bool>.Refused(OperationsCompanyErrors.ProofRequired));
        }

        Changes.Add((actor, input));
        Change = new OperationsCompanyChange(Guid.NewGuid(), "pending", new OperationsCompanyDetails(input.LegalName, input.TradingName, input.Email, input.Phone,
            new OperationsCompanyAddress(input.AddressLine1, input.AddressLine2, input.City, input.StateProvince, input.PostalCode, input.CountryCode)), input.Reason, actor.Name, DateTimeOffset.UtcNow, null, null);
        return Task.FromResult(OperationsPlatformCall<bool>.Ok(true));
    }

    public Task<OperationsPlatformCall<bool>> WithdrawChangeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken)
    {
        Change = Change is null ? null : Change with { Status = "withdrawn" };
        return Task.FromResult(OperationsPlatformCall<bool>.Ok(true));
    }

    public Task<OperationsSubscription?> GetSubscriptionAsync(OperationsPlatformActor actor, string language, CancellationToken cancellationToken) =>
        Task.FromResult<OperationsSubscription?>(new OperationsSubscription("Growth", "past_due", "monthly", 10, 4, 149m, "USD", null, DateTimeOffset.UtcNow.AddDays(12), CancelRequested,
            "GROWTH", 14.9m, 149m, 12));

    public static readonly Guid GrowthPlanId = Guid.Parse("5d0c1a2b-0000-4000-8000-000000000003");

    // Owner, 2026-11-19 (plan and licences): the plan changes Operations asked for.
    public List<(Guid PlanId, string Term, int Licences)> PlanChanges { get; } = new();

    public Task<IReadOnlyList<OperationsPlanOption>> ListPlansAsync(OperationsPlatformActor actor, string language, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<OperationsPlanOption>>(new[] { new OperationsPlanOption(GrowthPlanId, "GROWTH", "Growth", "USD", 14.9m, 149m, 2, 12) });

    public Task<OperationsPlatformCall<OperationsPlanQuote>> PreviewPlanChangeAsync(OperationsPlatformActor actor, Guid planId, string term, int licences, CancellationToken cancellationToken) =>
        Task.FromResult(Quote(planId, term, licences));

    public Task<OperationsPlatformCall<OperationsPlanQuote>> ChangePlanAsync(OperationsPlatformActor actor, Guid planId, string term, int licences, CancellationToken cancellationToken)
    {
        OperationsPlatformCall<OperationsPlanQuote> quote = Quote(planId, term, licences);

        if (quote.Succeeded)
        {
            PlanChanges.Add((planId, term, licences));
        }

        return Task.FromResult(quote);
    }

    // Owner, 2026-12-03 (Terms 9.1): the Owner's own cancellation, automatic charging and saved cards.
    public bool CancelRequested { get; set; }

    public bool AutoCharge { get; set; } = true;

    public static readonly Guid CardId = Guid.Parse("5d0c1a2b-0000-4000-8000-000000000004");

    public List<OperationsSavedCard> Cards { get; } = new() { new(CardId, "visa", "4242", 12, 2030, true, false) };

    public Task<OperationsPlatformCall<OperationsCancellation>> CancelSubscriptionAsync(OperationsPlatformActor actor, string? reason, CancellationToken cancellationToken)
    {
        if (OwnerRefusal(actor) is { } refused)
        {
            return Task.FromResult(OperationsPlatformCall<OperationsCancellation>.Refused(refused));
        }

        if (CancelRequested)
        {
            return Task.FromResult(OperationsPlatformCall<OperationsCancellation>.Refused(OperationsCompanyErrors.CancelAlreadyRequested));
        }

        CancelRequested = true;
        return Task.FromResult(OperationsPlatformCall<OperationsCancellation>.Ok(new OperationsCancellation(false, DateTimeOffset.UtcNow.AddDays(20))));
    }

    public Task<OperationsPlatformCall<bool>> ResumeSubscriptionAsync(OperationsPlatformActor actor, CancellationToken cancellationToken)
    {
        Error? refused = OwnerRefusal(actor) ?? (CancelRequested ? null : OperationsCompanyErrors.CancelNotRequested);
        CancelRequested = refused is null ? false : CancelRequested;
        return Task.FromResult(refused is null ? OperationsPlatformCall<bool>.Ok(true) : OperationsPlatformCall<bool>.Refused(refused));
    }

    public Task<OperationsPayments?> GetPaymentsAsync(OperationsPlatformActor actor, CancellationToken cancellationToken) =>
        Task.FromResult<OperationsPayments?>(new OperationsPayments(AutoCharge, AutoCharge ? DateTimeOffset.UtcNow.AddMonths(-2) : null, Cards.ToList()));

    public Task<OperationsPlatformCall<bool>> TurnOffAutoChargeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken)
    {
        Error? refused = OwnerRefusal(actor) ?? (AutoCharge ? null : OperationsCompanyErrors.AutoChargeAlreadyOff);
        AutoCharge = refused is null ? false : AutoCharge;
        return Task.FromResult(refused is null ? OperationsPlatformCall<bool>.Ok(true) : OperationsPlatformCall<bool>.Refused(refused));
    }

    public Task<OperationsPlatformCall<bool>> RemoveCardAsync(OperationsPlatformActor actor, Guid cardId, CancellationToken cancellationToken)
    {
        Error? refused = OwnerRefusal(actor) ?? (Cards.RemoveAll(card => card.CardId == cardId) > 0 ? null : OperationsCompanyErrors.CardNotFound);
        return Task.FromResult(refused is null ? OperationsPlatformCall<bool>.Ok(true) : OperationsPlatformCall<bool>.Refused(refused));
    }

    private static Error? OwnerRefusal(OperationsPlatformActor actor) =>
        actor.Role != "owner" ? OperationsAccessErrors.PermissionRequired : actor.StepUp ? null : OperationsAccessErrors.StepUpRequired;

    public Task<OperationsPlatformCall<bool>> CancelScheduledChangeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken) =>
        Task.FromResult(OperationsPlatformCall<bool>.Refused(OperationsCompanyErrors.PlanNoScheduledChange));

    // More licences are charged now; above the plan's 12 the change is refused, as Platform does.
    private static OperationsPlatformCall<OperationsPlanQuote> Quote(Guid planId, string term, int licences) =>
        planId != GrowthPlanId ? OperationsPlatformCall<OperationsPlanQuote>.Refused(OperationsCompanyErrors.PlanNotOffered)
        : licences > 12 ? OperationsPlatformCall<OperationsPlanQuote>.Refused(OperationsCompanyErrors.PlanAboveLimit)
        : OperationsPlatformCall<OperationsPlanQuote>.Ok(new OperationsPlanQuote(licences > 10 ? "now" : "at_period_end", "GROWTH", term, licences,
            licences > 10 ? 7.45m * (licences - 10) : 0m, 14.9m * licences, 14.9m * licences, "USD", DateTimeOffset.UtcNow));

    public Task<(IReadOnlyList<OperationsInvoice> Items, int TotalCount)> ListInvoicesAsync(OperationsPlatformActor actor, int page, int pageSize, CancellationToken cancellationToken) =>
        Task.FromResult<(IReadOnlyList<OperationsInvoice>, int)>((new[] { new OperationsInvoice(InvoiceId, "VX-2026-0042", "issued", "USD", 149m, 149m, DateTimeOffset.UtcNow.AddDays(-20), DateTimeOffset.UtcNow.AddDays(-5), true, false) }, 1));

    public Task<(IReadOnlyList<OperationsBillingDocument> Items, int TotalCount)> ListDocumentsAsync(OperationsPlatformActor actor, int page, int pageSize, CancellationToken cancellationToken) =>
        Task.FromResult<(IReadOnlyList<OperationsBillingDocument>, int)>((new[] { new OperationsBillingDocument("invoice", DocumentId, "VX-2026-0042", "VX-2026-0042", "en", DateTimeOffset.UtcNow.AddDays(-20)) }, 1));

    public Task<OperationsLegalFile?> GetDocumentAsync(OperationsPlatformActor actor, string kind, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(kind == "invoice" && documentId == DocumentId ? new OperationsLegalFile("%PDF-1.7 invoice"u8.ToArray(), "application/pdf") : null);

    public Task<OperationsPlatformCall<string>> CreatePayLinkAsync(OperationsPlatformActor actor, Guid invoiceId, CancellationToken cancellationToken) =>
        Task.FromResult(invoiceId == InvoiceId
            ? OperationsPlatformCall<string>.Ok("https://pay.example/link/" + invoiceId.ToString("N"))
            : OperationsPlatformCall<string>.Refused(OperationsCompanyErrors.InvoiceNotPayable));

    private static Vixly.Shared.Kernel.Errors.Error? Refuse(OperationsPlatformActor actor, bool stepUp) =>
        actor.Role is not ("owner" or "admin") ? OperationsAccessErrors.PermissionRequired : stepUp && !actor.StepUp ? OperationsAccessErrors.StepUpRequired : null;
}
