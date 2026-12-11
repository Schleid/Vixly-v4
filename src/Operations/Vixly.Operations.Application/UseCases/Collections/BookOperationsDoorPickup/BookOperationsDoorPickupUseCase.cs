using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup;

// =========================================================
// FILE: BookOperationsDoorPickupUseCase.cs
//
// PURPOSE:
// Staff book a door pickup for a customer.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Staff: ops.door_pickups.manage
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class BookOperationsDoorPickupUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public BookOperationsDoorPickupUseCase(
        OperationsAccess access,
        OperationsCollectionBooking booking,
        IOperationsCustomerRepository customers,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<BookOperationsDoorPickupResponse> ExecuteAsync(OperationsAuthorizationContext context, BookOperationsDoorPickupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? denied) = await _access.RequireAsync(context, OperationsPermissions.DoorPickupsManage, false, cancellationToken);

        if (denied is not null)
        {
            return BookOperationsDoorPickupResponse.Failure(denied);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) is { } refused)
        {
            return BookOperationsDoorPickupResponse.Failure(refused);
        }

        if (await _customers.GetAsync(request.CustomerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active } customer)
        {
            return BookOperationsDoorPickupResponse.Failure(OperationsCommonErrors.NotFound);
        }

        (OperationsCollectionRequest? booked, Error? error) = await _booking.BookAsync(context.RequiredTenantId, customer, new OperationsCollectionDraft(request.ShipmentId, request.Line1, request.Line2, request.City, request.Region, request.PostalCode, request.CountryCode, request.Date, request.ReadyFrom, request.Phone, request.Pieces, request.Weight, request.Contents, request.Note, request.RequestKey) { Kinds = request.Kinds }, access!.User.Id,
            request.PortalSlug, cancellationToken);

        if (booked is null)
        {
            _unitOfWork.DiscardChanges();
            return BookOperationsDoorPickupResponse.Failure(error!);
        }

        _audit.Record(access.User.Id, "ops.collections.booked", nameof(OperationsCollectionRequest), booked.Id, arguments: new { number = booked.Number, customer = customer.Id });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return BookOperationsDoorPickupResponse.Success(booked.Id, booked.Number);
        }

        _unitOfWork.DiscardChanges();
        return BookOperationsDoorPickupResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
