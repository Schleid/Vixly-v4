using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionErrors.cs
//
// PURPOSE:
// Error codes of door pickup (door pickup design 2026-12-01).
//
// RESPONSIBILITIES:
// - Name every refusal
//
// IMPORTANT NOTES:
// - Codes, never text (L-1)
// =========================================================
public static class OperationsCollectionErrors
{
    public static Error NotFound { get; } = Error.Create("ops.collections.not_found");

    public static Error NameRequired { get; } = Error.Create("ops.collections.name_required");

    public static Error WarehouseRequired { get; } = Error.Create("ops.collections.warehouse_required");

    public static Error PostalCodesInvalid { get; } = Error.Create("ops.collections.postal_codes_invalid");

    public static Error CitiesInvalid { get; } = Error.Create("ops.collections.cities_invalid");

    public static Error CoverageRequired { get; } = Error.Create("ops.collections.coverage_required");

    public static Error WindowInvalid { get; } = Error.Create("ops.collections.window_invalid");

    public static Error CutoffInvalid { get; } = Error.Create("ops.collections.cutoff_invalid");

    public static Error CapacityInvalid { get; } = Error.Create("ops.collections.capacity_invalid");

    public static Error FeeInvalid { get; } = Error.Create("ops.collections.fee_invalid");

    public static Error DateInvalid { get; } = Error.Create("ops.collections.date_invalid");

    public static Error TooManyDates { get; } = Error.Create("ops.collections.too_many_dates");

    public static Error TooManyAreas { get; } = Error.Create("ops.collections.too_many_areas");

    // A postal code or city already served by another active area of the company.
    public static Error Overlap { get; } = Error.Create("ops.collections.overlap");

    // Step 2: requests.
    public static Error NotOffered { get; } = Error.Create("ops.collections.not_offered");

    public static Error NotCovered { get; } = Error.Create("ops.collections.not_covered");

    public static Error DateClosed { get; } = Error.Create("ops.collections.date_closed");

    public static Error DateFull { get; } = Error.Create("ops.collections.date_full");

    public static Error ShipmentInvalid { get; } = Error.Create("ops.collections.shipment_invalid");

    public static Error PiecesInvalid { get; } = Error.Create("ops.collections.pieces_invalid");

    public static Error WeightInvalid { get; } = Error.Create("ops.collections.weight_invalid");

    public static Error ReadyInvalid { get; } = Error.Create("ops.collections.ready_invalid");

    public static Error PhoneRequired { get; } = Error.Create("ops.collections.phone_required");

    public static Error ContentsRequired { get; } = Error.Create("ops.collections.contents_required");

    public static Error NoteInvalid { get; } = Error.Create("ops.collections.note_invalid");

    public static Error ReasonRequired { get; } = Error.Create("ops.collections.reason_required");

    public static Error NotRequested { get; } = Error.Create("ops.collections.not_requested");

    // The cut-off has passed: the customer calls the company.
    public static Error TooLate { get; } = Error.Create("ops.collections.too_late");

    public static Error RequestNotFound { get; } = Error.Create("ops.collections.request_not_found");

    // Staff booking: no customer has this number or email.
    public static Error CustomerNotFound { get; } = Error.Create("ops.collections.customer_not_found");

    // Step 3: a request already on a route, or not on one.
    public static Error NotScheduled { get; } = Error.Create("ops.collections.not_scheduled");

    // Step 3: only goods picked up are received at the warehouse.
    public static Error NotPickedUp { get; } = Error.Create("ops.collections.not_picked_up");

    // Step 3: the pickup's date or warehouse is not the route's.
    public static Error NotForThisRoute { get; } = Error.Create("ops.collections.not_for_this_route");

    // Step 3: the shipment waits for goods still to be picked up before it is final.
    public static Error PickupPending { get; } = Error.Create("ops.collections.pickup_pending");

    // Owner, 2026-12-02: the pieces by kind do not add up, repeat a kind, or are too many.
    public static Error KindsInvalid { get; } = Error.Create("ops.collections.kinds_invalid");
}
