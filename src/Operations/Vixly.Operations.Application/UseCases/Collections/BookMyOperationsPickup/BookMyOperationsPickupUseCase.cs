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

namespace Vixly.Operations.Application.UseCases.Collections.BookMyOperationsPickup;

// =========================================================
// FILE: BookMyOperationsPickupUseCase.cs
//
// PURPOSE:
// The customer books a door pickup for one of their shipments.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Customer: the signed-in customer only (S-3); a request of another customer is not found
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class BookMyOperationsPickupUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public BookMyOperationsPickupUseCase(
        OperationsCustomerAccounts accounts,
        OperationsCollectionBooking booking,
        IOperationsUnitOfWork unitOfWork)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<BookMyOperationsPickupResponse> ExecuteAsync(OperationsAuthorizationContext context, BookMyOperationsPickupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return BookMyOperationsPickupResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) is { } refused)
        {
            return BookMyOperationsPickupResponse.Failure(refused);
        }

        (OperationsCollectionRequest? booked, Error? error) = await _booking.BookAsync(context.RequiredTenantId, signedIn.Customer, new OperationsCollectionDraft(request.ShipmentId, request.Line1, request.Line2, request.City, request.Region, request.PostalCode, request.CountryCode, request.Date, request.ReadyFrom, request.Phone, request.Pieces, request.Weight, request.Contents, request.Note, request.RequestKey) { Kinds = request.Kinds }, null,
            request.PortalSlug, cancellationToken);

        if (booked is null)
        {
            _unitOfWork.DiscardChanges();
            return BookMyOperationsPickupResponse.Failure(error!);
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return BookMyOperationsPickupResponse.Success(booked.Id, booked.Number);
        }

        _unitOfWork.DiscardChanges();
        return BookMyOperationsPickupResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
