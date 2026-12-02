using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionRequest.cs
//
// PURPOSE:
// A door pickup booked for a date at an address, for one of the customer’s shipments (door pickup design 2026-12-01, sections 4.3 to 4.5).
//
// RESPONSIBILITIES:
// - Keep what is picked up, where, when, and the fee fixed when it was booked
// - Move it to another date or cancel it while it is only requested
// - Say what the pickup costs for a number of pieces
// - Step 3: on a route, picked up or missed by the driver, received at the warehouse, billed on the shipment's invoice
//
// IMPORTANT NOTES:
// - Booked only on a date the area serves and before its cut-off; the caller checks the calendar and the capacity
// - The fee is copied from the area at booking: a later price change never alters it
// - Never deleted; a cancelled request keeps its reason
// =========================================================
public sealed class OperationsCollectionRequest : OperationsEntity
{
    public const int MaxPieces = 200;

    public const decimal MaxWeight = 20_000m;

    public const int ContentsMaxLength = 300;

    public const int NoteMaxLength = 300;

    public const int PhoneMaxLength = 30;

    public const int ReasonMaxLength = 300;

    private OperationsCollectionRequest()
    {
        Number = string.Empty;
        Contents = string.Empty;
        Phone = string.Empty;
        Address = null!;
    }

    private OperationsCollectionRequest(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Number = string.Empty;
        Contents = string.Empty;
        Phone = string.Empty;
        Address = null!;
    }

    public string Number { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid ShipmentId { get; private set; }

    public Guid AreaId { get; private set; }

    public Guid WarehouseId { get; private set; }

    public DateOnly PickupDate { get; private set; }

    public TimeOnly ReadyFrom { get; private set; }

    public OperationsPostalAddress Address { get; private set; }

    public string Phone { get; private set; }

    public int Pieces { get; private set; }

    // Kilograms, as the customer estimated them; optional.
    public decimal? Weight { get; private set; }

    public string Contents { get; private set; }

    public string? Note { get; private set; }

    public OperationsCollectionFee Fee { get; private set; }

    public decimal FeeAmount { get; private set; }

    public int? FreeFromPieces { get; private set; }

    public decimal? MissedFee { get; private set; }

    public OperationsCollectionStatus Status { get; private set; }

    public string? CancelReason { get; private set; }

    // True when the customer cancelled; false when staff or the system did.
    public bool? CancelledByCustomer { get; private set; }

    // Staff who booked it for the customer; null when the customer booked on the portal.
    public Guid? BookedByUserId { get; private set; }

    public Guid? RequestKey { get; private set; }

    // Step 3 (2026-12-02): the route it is on while scheduled.
    public Guid? RouteId { get; private set; }

    public int? PiecesTaken { get; private set; }

    public string? MissReason { get; private set; }

    public string? MissNote { get; private set; }

    public DateTimeOffset? PickedUpUtc { get; private set; }

    public DateTimeOffset? ReceivedUtc { get; private set; }

    public Guid? ReceivedByUserId { get; private set; }

    // The invoice its fee went on, once billed.
    public Guid? InvoiceId { get; private set; }

    // Cancelled by the system because the company's plan no longer has door pickup (design section 4.9).
    public bool Withdrawn { get; private set; }

    // Owner, 2026-12-02: the pieces by kind, when given (optional); their counts add up to Pieces.
    private readonly List<OperationsCollectionPieceKind> _kinds = new();

    public IReadOnlyList<OperationsCollectionPieceKind> Kinds => _kinds;

    public const int MaxKinds = 10;

    // Paid to the driver at the door (the company's policy): the fee is on its own invoice.
    public bool PaidAtDoor { get; private set; }

    // "2 Barrel, 1 Box", or null.
    public string? KindsLine => _kinds.Count == 0 ? null : string.Join(", ", _kinds.Select(kind => kind.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + kind.Name));

    // Why a pickup is missed (a fixed list: the customer sees it).
    public static IReadOnlyList<string> MissReasons { get; } = new[] { "not_ready", "no_one_there", "refused", "address_wrong", "other" };

    // The reasons that bring the missed-pickup fee: the goods were not ready or no one was there.
    public static IReadOnlyList<string> ChargedMisses { get; } = new[] { "not_ready", "no_one_there" };

    // Still on its way to the warehouse: the shipment is not final before these goods are in.
    public bool Pending => Status is OperationsCollectionStatus.Requested or OperationsCollectionStatus.Scheduled or OperationsCollectionStatus.PickedUp;

    // What the customer owes for it: the fee for the pieces taken, or the missed fee for a miss that was the customer's; nothing otherwise.
    public decimal ChargeDue => Status switch
    {
        OperationsCollectionStatus.PickedUp or OperationsCollectionStatus.Received => FeeFor(PiecesTaken ?? Pieces),
        OperationsCollectionStatus.Missed when MissReason is not null && ChargedMisses.Contains(MissReason, StringComparer.Ordinal) => MissedFee ?? 0m,
        _ => 0m
    };

    public static OperationsCollectionRequest Book(Guid tenantId, string number, Guid customerId, Guid shipmentId, OperationsCollectionArea area, DateOnly pickupDate, TimeOnly readyFrom,
        OperationsPostalAddress address, string? phone, int pieces, decimal? weight, string? contents, string? note, Guid? bookedByUserId, Guid? requestKey, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(area);
        ArgumentNullException.ThrowIfNull(address);

        if (pieces < 1 || pieces > MaxPieces)
        {
            throw new DomainException(OperationsCollectionErrors.PiecesInvalid);
        }

        if (weight is { } kilograms && (kilograms <= 0 || kilograms > MaxWeight))
        {
            throw new DomainException(OperationsCollectionErrors.WeightInvalid);
        }

        if (readyFrom >= area.WindowTo)
        {
            throw new DomainException(OperationsCollectionErrors.ReadyInvalid);
        }

        OperationsCollectionRequest request = new(tenantId, utcNow)
        {
            Number = string.IsNullOrWhiteSpace(number) ? throw new ArgumentException("A number is required.", nameof(number)) : number,
            CustomerId = customerId,
            ShipmentId = shipmentId,
            AreaId = area.Id,
            WarehouseId = area.WarehouseId,
            PickupDate = pickupDate,
            ReadyFrom = readyFrom < area.WindowFrom ? area.WindowFrom : readyFrom,
            Address = address,
            Phone = Text(phone, PhoneMaxLength, true, OperationsCollectionErrors.PhoneRequired)!,
            Pieces = pieces,
            Weight = weight,
            Contents = Text(contents, ContentsMaxLength, true, OperationsCollectionErrors.ContentsRequired)!,
            Note = Text(note, NoteMaxLength, false, OperationsCollectionErrors.NoteInvalid),
            Fee = area.Fee,
            FeeAmount = area.FeeAmount,
            FreeFromPieces = area.FreeFromPieces,
            MissedFee = area.MissedFee,
            Status = OperationsCollectionStatus.Requested,
            BookedByUserId = bookedByUserId,
            RequestKey = requestKey
        };
        return request;
    }

    // What the pickup costs for this many pieces, with the fee fixed at booking.
    public decimal FeeFor(int pieces) => Fee switch
    {
        _ when FreeFromPieces is { } free && pieces >= free => 0m,
        OperationsCollectionFee.PerPickup => FeeAmount,
        OperationsCollectionFee.PerPiece => FeeAmount * Math.Max(pieces, 0),
        _ => 0m
    };

    // Only a request on no route yet moves; the caller checks the new date in the area's calendar.
    public void Move(DateOnly pickupDate, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Requested)
        {
            throw new DomainException(OperationsCollectionErrors.NotRequested);
        }

        PickupDate = pickupDate;
        MarkAsModified(utcNow);
    }

    public void Cancel(string? reason, bool byCustomer, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Requested)
        {
            throw new DomainException(OperationsCollectionErrors.NotRequested);
        }

        string? text = Text(reason, ReasonMaxLength, !byCustomer, OperationsCollectionErrors.ReasonRequired);
        (Status, CancelReason, CancelledByCustomer) = (OperationsCollectionStatus.Cancelled, text, byCustomer);
        MarkAsModified(utcNow);
    }

    // The pieces by kind (optional): each count 1 to 200, at most ten lines, one line per item type, adding up to the pieces.
    public void DescribePieces(IReadOnlyList<OperationsCollectionPieceKind>? kinds, DateTimeOffset utcNow)
    {
        List<OperationsCollectionPieceKind> lines = kinds?.ToList() ?? new List<OperationsCollectionPieceKind>();

        if (lines.Count > MaxKinds || lines.Any(kind => kind.Count < 1 || kind.Count > MaxPieces || string.IsNullOrWhiteSpace(kind.Name) || kind.Name.Length > 100)
            || lines.Select(kind => kind.ItemTypeId).Distinct().Count() != lines.Count || (lines.Count > 0 && lines.Sum(kind => kind.Count) != Pieces))
        {
            throw new DomainException(OperationsCollectionErrors.KindsInvalid);
        }

        _kinds.Clear();
        _kinds.AddRange(lines);
        MarkAsModified(utcNow);
    }

    // Collected by the driver at the door, on its own invoice (the company's policy).
    public void PaidToDriver(Guid invoiceId, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.PickedUp)
        {
            throw new DomainException(OperationsCollectionErrors.NotPickedUp);
        }

        (InvoiceId, PaidAtDoor) = (invoiceId, true);
        MarkAsModified(utcNow);
    }

    // Put on a route of its warehouse for its date.
    public void Schedule(Guid routeId, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Requested)
        {
            throw new DomainException(OperationsCollectionErrors.NotRequested);
        }

        (Status, RouteId) = (OperationsCollectionStatus.Scheduled, routeId);
        MarkAsModified(utcNow);
    }

    // Taken off a route before it left (stop removed, route cancelled): requested again.
    public void Unschedule(DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Scheduled)
        {
            throw new DomainException(OperationsCollectionErrors.NotScheduled);
        }

        (Status, RouteId) = (OperationsCollectionStatus.Requested, null);
        MarkAsModified(utcNow);
    }

    public void PickedUp(int pieces, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Scheduled)
        {
            throw new DomainException(OperationsCollectionErrors.NotScheduled);
        }

        if (pieces < 1 || pieces > MaxPieces)
        {
            throw new DomainException(OperationsCollectionErrors.PiecesInvalid);
        }

        (Status, PiecesTaken, PickedUpUtc) = (OperationsCollectionStatus.PickedUp, pieces, utcNow);
        MarkAsModified(utcNow);
    }

    public void Missed(string reason, string? note, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Scheduled)
        {
            throw new DomainException(OperationsCollectionErrors.NotScheduled);
        }

        if (!MissReasons.Contains(reason, StringComparer.Ordinal))
        {
            throw new DomainException(OperationsCollectionErrors.ReasonRequired);
        }

        (Status, MissReason, MissNote) = (OperationsCollectionStatus.Missed, reason, Text(note, ReasonMaxLength, false, OperationsCollectionErrors.NoteInvalid));
        MarkAsModified(utcNow);
    }

    // The goods arrived at the warehouse (design section 4.7); staff then add the pieces to the shipment as at the counter.
    public void Receive(Guid userId, DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.PickedUp)
        {
            throw new DomainException(OperationsCollectionErrors.NotPickedUp);
        }

        (Status, ReceivedUtc, ReceivedByUserId) = (OperationsCollectionStatus.Received, utcNow, userId);
        MarkAsModified(utcNow);
    }

    public void Billed(Guid invoiceId, DateTimeOffset utcNow)
    {
        InvoiceId = invoiceId;
        MarkAsModified(utcNow);
    }

    // The plan lost door pickup: a request not yet on a route is cancelled by the system (design section 4.9).
    public void Withdraw(DateTimeOffset utcNow)
    {
        if (Status != OperationsCollectionStatus.Requested)
        {
            throw new DomainException(OperationsCollectionErrors.NotRequested);
        }

        (Status, Withdrawn, CancelledByCustomer) = (OperationsCollectionStatus.Cancelled, true, false);
        MarkAsModified(utcNow);
    }

    private static string? Text(string? value, int maxLength, bool required, Vixly.Shared.Kernel.Errors.Error error)
    {
        string? text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        if ((required && text is null) || (text is not null && (text.Length > maxLength || text.Any(char.IsControl) || text.IndexOfAny(['<', '>']) >= 0)))
        {
            throw new DomainException(error);
        }

        return text;
    }
}
