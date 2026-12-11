namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCompanyClient.cs
//
// PURPOSE:
// The company's account at Vixly: details, contacts, change requests and billing (Platform, Slice 1E).
//
// RESPONSIBILITIES:
// - Read and change what Platform keeps about the company
// - Read the plan, invoices and billing PDFs; ask for a pay link
//
// IMPORTANT NOTES:
// - Platform checks the role (owner, admin) and the step-up of the actor
// =========================================================
public interface IOperationsCompanyClient
{
    Task<OperationsPlatformCall<OperationsCompany>> GetAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> UpdateAsync(OperationsPlatformActor actor, IReadOnlyList<OperationsCompanyContact> contacts, string language, string timeZone, CancellationToken cancellationToken);

    // 2026-10-25: the owner saves the company profile directly (everything but the legal name).
    Task<OperationsPlatformCall<bool>> UpdateProfileAsync(OperationsPlatformActor actor, OperationsCompanyChangeInput input, CancellationToken cancellationToken);

    Task<OperationsCompanyChange?> GetChangeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> SubmitChangeAsync(OperationsPlatformActor actor, OperationsCompanyChangeInput input, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> WithdrawChangeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    Task<OperationsSubscription?> GetSubscriptionAsync(OperationsPlatformActor actor, string language, CancellationToken cancellationToken);

    Task<(IReadOnlyList<OperationsInvoice> Items, int TotalCount)> ListInvoicesAsync(OperationsPlatformActor actor, int page, int pageSize, CancellationToken cancellationToken);

    Task<(IReadOnlyList<OperationsBillingDocument> Items, int TotalCount)> ListDocumentsAsync(OperationsPlatformActor actor, int page, int pageSize, CancellationToken cancellationToken);

    Task<OperationsLegalFile?> GetDocumentAsync(OperationsPlatformActor actor, string kind, Guid documentId, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<string>> CreatePayLinkAsync(OperationsPlatformActor actor, Guid invoiceId, CancellationToken cancellationToken);

    // Owner, 2026-11-19 (plan and licences): the plans offered, a change previewed or made, the scheduled change cancelled.
    Task<IReadOnlyList<OperationsPlanOption>> ListPlansAsync(OperationsPlatformActor actor, string language, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<OperationsPlanQuote>> PreviewPlanChangeAsync(OperationsPlatformActor actor, Guid planId, string term, int licences, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<OperationsPlanQuote>> ChangePlanAsync(OperationsPlatformActor actor, Guid planId, string term, int licences, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> CancelScheduledChangeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    // Owner, 2026-12-03 (Terms 9.1): the company cancels, keeps its subscription, turns off automatic charging or removes a saved card by itself.
    Task<OperationsPlatformCall<OperationsCancellation>> CancelSubscriptionAsync(OperationsPlatformActor actor, string? reason, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> ResumeSubscriptionAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    Task<OperationsPayments?> GetPaymentsAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> TurnOffAutoChargeAsync(OperationsPlatformActor actor, CancellationToken cancellationToken);

    Task<OperationsPlatformCall<bool>> RemoveCardAsync(OperationsPlatformActor actor, Guid cardId, CancellationToken cancellationToken);
}
