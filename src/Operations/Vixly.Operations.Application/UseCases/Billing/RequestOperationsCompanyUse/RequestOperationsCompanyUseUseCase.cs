using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.RequestOperationsCompanyUse;

// =========================================================
// FILE: RequestOperationsCompanyUseUseCase.cs
//
// PURPOSE:
// Ask to clear a company shipment's invoice in full as company use (owner, 2026-11-05, C-4, C-5).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.company_shipments.send at the invoice's warehouse; only a company shipment's issued invoice, nothing paid on it
// - One request at a time per invoice; someone else, with ops.company_shipments.approve for the whole company, decides
// - Recorded in the activity history
// =========================================================
public sealed class RequestOperationsCompanyUseUseCase
{
    private readonly OperationsBillingDesk _desk;

    private readonly IOperationsBillingRepository _billing;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public RequestOperationsCompanyUseUseCase(
        OperationsBillingDesk desk,
        IOperationsBillingRepository billing,
        IOperationsReceivingRepository receiving,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<RequestOperationsCompanyUseResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        RequestOperationsCompanyUseRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> warehouses, Error? refused) =
            await _desk.OpenAsync(context, OperationsPermissions.CompanyShipmentsSend, cancellationToken);

        if (refused is not null)
        {
            return RequestOperationsCompanyUseResponse.Failure(refused);
        }

        if (request.RequestKey != Guid.Empty && await _billing.FindByRequestKeyAsync(request.RequestKey, cancellationToken) is { } already)
        {
            return RequestOperationsCompanyUseResponse.Success(already.Id);
        }

        if (await _receiving.GetShipmentAsync(request.ShipmentId, cancellationToken) is not { } shipment || !shipment.IsCompanyUse)
        {
            return RequestOperationsCompanyUseResponse.Failure(OperationsBillingErrors.NotCompanyShipment);
        }

        Vixly.Operations.Domain.Billing.OperationsInvoice? invoice = (await _billing.ListShipmentInvoicesAsync(new[] { shipment.Id }, cancellationToken))
            .FirstOrDefault(item => item.Kind == OperationsInvoiceKind.Shipment && item.Status == OperationsInvoiceStatus.Issued);

        if (invoice is null || warehouses.All(warehouse => warehouse.Id != invoice.WarehouseId))
        {
            return RequestOperationsCompanyUseResponse.Failure(OperationsBillingErrors.InvoiceNotFound);
        }

        // Priced, then cleared, never paid (C-4): something paid on it is given back first.
        if (invoice.PaidTotal > 0m || invoice.PendingTotal > 0m)
        {
            return RequestOperationsCompanyUseResponse.Failure(OperationsBillingErrors.CompanyUseNotAllowed);
        }

        if (await _billing.RequestOpenAsync(invoice.Id, cancellationToken))
        {
            return RequestOperationsCompanyUseResponse.Failure(OperationsBillingErrors.RequestOpen);
        }

        // Tracked: the open invoice's credit notes are compared against it when approved.
        if (await _billing.GetInvoiceAsync(invoice.Id, cancellationToken) is not { } tracked)
        {
            return RequestOperationsCompanyUseResponse.Failure(OperationsBillingErrors.InvoiceNotFound);
        }

        Guid key = request.RequestKey == Guid.Empty ? Guid.NewGuid() : request.RequestKey;
        OperationsCreditNote note;

        try
        {
            note = OperationsCreditNote.RequestCompanyUse(tracked.TenantId, tracked, request.Reason, access!.User.Id, key, _timeProvider.GetUtcNow());
        }
        catch (DomainException exception)
        {
            return RequestOperationsCompanyUseResponse.Failure(exception.Error);
        }

        _billing.Add(note);
        _audit.Record(access.User.Id, "ops.invoices.company_use_requested", nameof(OperationsCreditNote), note.Id,
            after: new { invoice = tracked.Number, shipment = shipment.Number, total = note.Total, reason = note.Reason });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return RequestOperationsCompanyUseResponse.Success(note.Id);
        }

        _unitOfWork.DiscardChanges();
        return await _billing.FindByRequestKeyAsync(key, cancellationToken) is { } made
            ? RequestOperationsCompanyUseResponse.Success(made.Id)
            : RequestOperationsCompanyUseResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
