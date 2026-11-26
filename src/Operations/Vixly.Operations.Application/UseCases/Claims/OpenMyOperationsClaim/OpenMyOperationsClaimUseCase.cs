using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Claims.OpenMyOperationsClaim;

// =========================================================
// FILE: OpenMyOperationsClaimUseCase.cs
//
// PURPOSE:
// The customer opens a claim on one of its shipments, or one parcel of it, with a first file if it has one (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only when the company lets customers open claims on the portal (off by default)
// - Only the customer's own booked shipment, and a parcel of it; one open claim per shipment, parcel and kind (the case holds the rest)
// - The company's deadline flags a late claim; it is still accepted (owner, I-5)
// - The file: PDF, PNG or JPEG, checked by its first bytes, up to 10 MB
// =========================================================
public sealed class OpenMyOperationsClaimUseCase
{
    private readonly OperationsMyClaims _my;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly IOperationsSettingsRepository _settings;

    private readonly Vixly.Operations.Application.Settings.OperationsNumbering _numbering;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OpenMyOperationsClaimUseCase(
        OperationsMyClaims my,
        IOperationsClaimRepository claims,
        IOperationsReceivingRepository receiving,
        IOperationsSettingsRepository settings,
        Vixly.Operations.Application.Settings.OperationsNumbering numbering,
        IOperationsFileStore files,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _my = my ?? throw new ArgumentNullException(nameof(my));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _numbering = numbering ?? throw new ArgumentNullException(nameof(numbering));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<OpenMyOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        OpenMyOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _my.CustomerAsync(request.SessionToken, cancellationToken) is not { } customer)
        {
            return OpenMyOperationsClaimResponse.Failure(Vixly.Operations.Application.Customers.OperationsCustomerAuthErrors.SessionRequired);
        }

        if (!await _my.MayOpenAsync(context.RequiredTenantId, cancellationToken))
        {
            return OpenMyOperationsClaimResponse.Failure(OperationsClaimErrors.PortalClosed);
        }

        if (!Vixly.Operations.Application.Receiving.OperationsCommandKey.IsValid(request.CommandKey))
        {
            return OpenMyOperationsClaimResponse.Failure(Vixly.Operations.Domain.Tracking.OperationsTrackingErrors.IdempotencyKeyInvalid);
        }

        if (await _receiving.GetShipmentAsync(request.ShipmentId, cancellationToken) is not { IsBooked: true } shipment || shipment.CustomerId != customer.Id)
        {
            return OpenMyOperationsClaimResponse.Failure(OperationsClaimErrors.ShipmentNotFound);
        }

        IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> parcels = await _receiving.ListShipmentParcelsAsync(shipment.Id, cancellationToken);

        if (request.ParcelId is { } chosen && parcels.All(parcel => parcel.Id != chosen))
        {
            return OpenMyOperationsClaimResponse.Failure(OperationsClaimErrors.ShipmentNotFound);
        }

        IReadOnlyList<OperationsClaim> open = await _claims.ListOpenAsync(shipment.Id, request.Kind, cancellationToken);

        if (open.FirstOrDefault(item => item.Repeats(request.CommandKey)) is { } sent)
        {
            return OpenMyOperationsClaimResponse.Success(sent.Id, sent.Number);
        }

        // The incident has its case already: staff add to it, and the customer writes there.
        if (open.Any(item => item.ParcelIds.Count == 0 || request.ParcelId is null || item.ParcelIds.Contains(request.ParcelId.Value)))
        {
            return OpenMyOperationsClaimResponse.Failure(OperationsClaimErrors.AnotherOpen);
        }

        string? type = null;

        if (request.File is { Length: > 0 } content
            && (content.Length > Vixly.Operations.Domain.Holds.OperationsHoldLimits.MaxDocumentBytes || (type = Vixly.Operations.Application.Holds.OperationsDocumentInspector.TypeOf(content)) is null))
        {
            return OpenMyOperationsClaimResponse.Failure(OperationsClaimErrors.FileInvalid);
        }

        DateTimeOffset utcNow = _my.UtcNow;
        Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);
        OperationsClaim claim;

        try
        {
            string number = await _numbering.NextAsync(Vixly.Operations.Domain.Settings.OperationsNumberKind.Claim, cancellationToken);
            string currency = shipment.BookedCurrencyCode ?? settings?.CurrencyCode ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.DefaultCurrency;
            claim = OperationsClaim.Open(context.RequiredTenantId, number, customer.Id, shipment.Id, OperationsClaimDesk.WarehouseOf(shipment),
                request.ParcelId is { } parcelId ? new[] { parcelId } : Array.Empty<Guid>(), request.Kind, request.FoundOn ?? DateOnly.FromDateTime(utcNow.UtcDateTime),
                request.Description, request.AmountClaimed, currency, true, null, OperationsClaimDesk.Deadline(settings, shipment, request.Kind), utcNow);

            if (type is not null)
            {
                string key = await _files.SaveAsync(context.RequiredTenantId, "claims", request.File!, type, cancellationToken);
                claim.Attach(key, type, Vixly.Operations.Application.Holds.OperationsDocumentInspector.Sha256(request.File!), System.IO.Path.GetFileName(request.FileName ?? string.Empty),
                    request.File!.Length, true, null, utcNow);
            }
        }
        catch (DomainException exception)
        {
            return OpenMyOperationsClaimResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _claims.Add(claim);
        _audit.Record(null, "ops.claims.opened_by_customer", nameof(OperationsClaim), claim.Id,
            after: new { number = claim.Number, customer = customer.Id, shipment = claim.ShipmentId, kind = claim.Kind.ToString(), amount = claim.AmountClaimed, late = claim.Late, files = claim.Files.Count });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return OpenMyOperationsClaimResponse.Success(claim.Id, claim.Number);
        }

        // Sent twice at once: the other request saved it.
        _unitOfWork.DiscardChanges();
        return (await _claims.ListOpenAsync(shipment.Id, request.Kind, cancellationToken)).FirstOrDefault(item => item.Repeats(request.CommandKey)) is { } saved
            ? OpenMyOperationsClaimResponse.Success(saved.Id, saved.Number)
            : OpenMyOperationsClaimResponse.Failure(Vixly.Operations.Domain.Common.OperationsCommonErrors.ConcurrencyConflict);
    }
}
