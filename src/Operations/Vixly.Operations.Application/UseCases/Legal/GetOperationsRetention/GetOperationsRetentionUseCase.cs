using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsRetention;

// =========================================================
// FILE: GetOperationsRetentionUseCase.cs
//
// PURPOSE:
// Reads the company's keeping periods and the last runs of the clean-up (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; the legal view right opens it
// =========================================================
public sealed class GetOperationsRetentionUseCase
{
    private readonly OperationsLegalDesk _legal;

    private readonly IOperationsRetentionStore _store;

    public GetOperationsRetentionUseCase(OperationsLegalDesk legal, IOperationsRetentionStore store)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public async Task<GetOperationsRetentionResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsRetentionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.LegalView, false, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsRetentionResponse.Failure(refused);
        }

        Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _legal.Settings.FindAsync(cancellationToken);
        OperationsRetentionPeriods periods = new(settings?.KeepClosedAccountsMonths, settings?.KeepPhotosMonths, settings?.KeepConversationsMonths, settings?.KeepTextLogMonths);
        return GetOperationsRetentionResponse.Success(periods, await _store.RecentRunsAsync(10, cancellationToken),
            (int)Vixly.Operations.Domain.Delivery.OperationsDriverPosition.KeptFor.TotalDays, view!.HasTenantWide(OperationsPermissions.LegalManage));
    }
}
