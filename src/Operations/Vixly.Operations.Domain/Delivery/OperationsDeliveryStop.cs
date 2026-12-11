using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Pickup;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Delivery;

// =========================================================
// FILE: OperationsDeliveryStop.cs
//
// PURPOSE:
// One shipment delivered at its address on a route (Slice 7 step 3, R-7, R-13, R-15).
//
// RESPONSIBILITIES:
// - Delivered, with who received it and the proof the company asks, and the cash collected; or failed with a reason
//
// IMPORTANT NOTES:
// - The ID's last 4 characters only, never the full number
// - Done once; never changed
// =========================================================
public sealed class OperationsDeliveryStop : OperationsEntity
{
    public const int NoteMaxLength = 300;

    private OperationsDeliveryStop()
    {
    }

    private OperationsDeliveryStop(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
    }

    public Guid RouteId { get; private set; }

    public Guid ShipmentId { get; private set; }

    // Door pickup step 3 (2026-12-02): a delivery, or a door pickup of the shipment's goods at the sender's address.
    public OperationsStopKind Kind { get; private set; } = OperationsStopKind.Delivery;

    public Guid? CollectionRequestId { get; private set; }

    // The pieces the driver actually took at a pickup (may differ from the request).
    public int? PiecesTaken { get; private set; }

    public bool IsPickup => Kind == OperationsStopKind.Pickup;

    public int Sequence { get; private set; }

    public int ParcelCount { get; private set; }

    public OperationsStopStatus Status { get; private set; }

    public string? ReceiverName { get; private set; }

    public OperationsPickupIdKind? IdKind { get; private set; }

    public string? IdLast { get; private set; }

    public string? SignatureKey { get; private set; }

    public string? PhotoKey { get; private set; }

    // Owner, 2026-12-03 (keeping data): the signature and photo files go at the end of the company's period; returns their keys to delete.
    public IReadOnlyList<string> ForgetProofFiles(DateTimeOffset utcNow)
    {
        string[] keys = new[] { SignatureKey, PhotoKey }.OfType<string>().ToArray();

        if (keys.Length > 0)
        {
            (SignatureKey, PhotoKey) = (null, null);
            MarkAsModified(utcNow);
        }

        return keys;
    }

    public bool CodeChecked { get; private set; }

    // Slice 12B: recorded without a signal and the code typed was not accepted when it was sent; the desk follows up.
    public bool CodeUnconfirmed { get; private set; }

    // Entered by staff from the printed run sheet: the signature is on the paper (R-12).
    public bool FromSheet { get; private set; }

    public decimal CashCollected { get; private set; }

    // The invoices the cash was collected for (ids, comma separated): owed nothing more at the door until paid in (review).
    public string? CollectedInvoices { get; private set; }

    public IReadOnlyList<Guid> CollectedInvoiceIds => CollectedInvoices is null
        ? Array.Empty<Guid>()
        : CollectedInvoices.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList();

    public string? FailureReason { get; private set; }

    public string? Note { get; private set; }

    public DateTimeOffset? DoneUtc { get; private set; }

    public Guid? DoneByUserId { get; private set; }

    public bool IsDone => Status != OperationsStopStatus.Pending;

    // Slice 12C (owner H-5): the hash of the private link in the "out for delivery" notice; it shows this stop's driver, on the route's day only.
    public string? TrackTokenHash { get; private set; }

    public void Track(string tokenHash, DateTimeOffset utcNow)
    {
        TrackTokenHash = OperationsTokenLength(tokenHash);
        MarkAsModified(utcNow);
    }

    // Driver and customer apps (2026-12-10, section 4.3): the "driver is N minutes away" notice, sent once for this stop with its own private link.
    public string? NearTokenHash { get; private set; }

    public DateTimeOffset? NearbyUtc { get; private set; }

    public int? NearbyMinutes { get; private set; }

    // The road travel times asked for this stop (paid calls, a few at most), and the latest answer.
    public int RoadChecks { get; private set; }

    public int? RoadMinutes { get; private set; }

    public DateTimeOffset? RoadCheckedUtc { get; private set; }

    public bool NearbySent => NearbyUtc is not null;

    // The driver is close: remembered once, whatever the notice's channel.
    public void Nearby(int minutes, DateTimeOffset utcNow)
    {
        if (IsDone || NearbySent)
        {
            return;
        }

        NearbyUtc = utcNow;
        NearbyMinutes = Math.Max(0, minutes);
        MarkAsModified(utcNow);
    }

    public void TrackNear(string tokenHash, DateTimeOffset utcNow)
    {
        NearTokenHash = OperationsTokenLength(tokenHash);
        MarkAsModified(utcNow);
    }

    // A road travel time was asked (minutes when the map service answered).
    public void RoadChecked(int? minutes, DateTimeOffset utcNow)
    {
        RoadChecks++;
        RoadMinutes = minutes is null ? RoadMinutes : Math.Max(0, minutes.Value);
        RoadCheckedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    private static string OperationsTokenLength(string hash) =>
        hash is { Length: 64 } && hash.All(char.IsAsciiHexDigitLower) ? hash : throw new ArgumentException("A SHA-256 hash in lower-case hex is required.", nameof(hash));

    public static OperationsDeliveryStop Create(Guid tenantId, Guid routeId, Guid shipmentId, int sequence, int parcelCount, DateTimeOffset utcNow) =>
        new(tenantId, utcNow) { RouteId = routeId, ShipmentId = shipmentId, Sequence = sequence, ParcelCount = parcelCount, Status = OperationsStopStatus.Pending };

    // A door pickup on the route: the request's shipment, the pieces asked for.
    public static OperationsDeliveryStop CreatePickup(Guid tenantId, Guid routeId, Vixly.Operations.Domain.Collections.OperationsCollectionRequest request, int sequence, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new(tenantId, utcNow)
        {
            RouteId = routeId, ShipmentId = request.ShipmentId, Sequence = sequence, ParcelCount = request.Pieces, Status = OperationsStopStatus.Pending, Kind = OperationsStopKind.Pickup,
            CollectionRequestId = request.Id
        };
    }

    // Picked up: the sender who handed the goods over, the pieces taken, and the proofs the company asks for. Stored as done (Delivered).
    public void PickUp(string? senderName, int pieces, string? signatureKey, string? photoKey, bool fromSheet, Guid userId, DateTimeOffset utcNow, decimal cash = 0m)
    {
        if (!IsPickup)
        {
            throw new DomainException(OperationsDeliveryErrors.StopKindWrong);
        }

        if (IsDone)
        {
            throw new DomainException(OperationsDeliveryErrors.StopDone);
        }

        string name = senderName?.Trim() ?? string.Empty;

        if (name.Length is 0 or > OperationsPickupRelease.NameMaxLength || name.Any(char.IsControl) || name.IndexOfAny(['<', '>']) >= 0)
        {
            throw new DomainException(OperationsDeliveryErrors.ReceiverRequired);
        }

        if (pieces < 1 || pieces > Vixly.Operations.Domain.Collections.OperationsCollectionRequest.MaxPieces)
        {
            throw new DomainException(Vixly.Operations.Domain.Collections.OperationsCollectionErrors.PiecesInvalid);
        }

        if (cash < 0m)
        {
            throw new DomainException(OperationsDeliveryErrors.CashInvalid);
        }

        // Owner, 2026-12-02: the pickup fee collected at the door, when the company's policy says so; settled with the route.
        (Status, ReceiverName, PiecesTaken, SignatureKey, PhotoKey, FromSheet, DoneUtc, DoneByUserId, CashCollected) =
            (OperationsStopStatus.Delivered, name, pieces, signatureKey, photoKey, fromSheet, utcNow, userId, cash);
        MarkAsModified(utcNow);
    }

    // Missed: why (the reasons of a missed pickup) and an optional note. Stored as done (Failed).
    public void Miss(string? reason, string? note, Guid userId, DateTimeOffset utcNow)
    {
        if (!IsPickup)
        {
            throw new DomainException(OperationsDeliveryErrors.StopKindWrong);
        }

        if (IsDone)
        {
            throw new DomainException(OperationsDeliveryErrors.StopDone);
        }

        string? text = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (reason is null || !Vixly.Operations.Domain.Collections.OperationsCollectionRequest.MissReasons.Contains(reason, StringComparer.Ordinal)
            || (text is not null && (text.Length > NoteMaxLength || text.Any(char.IsControl) || text.IndexOfAny(['<', '>']) >= 0)) || (reason == "other" && text is null))
        {
            throw new DomainException(OperationsDeliveryErrors.ReasonRequired);
        }

        (Status, FailureReason, Note, DoneUtc, DoneByUserId) = (OperationsStopStatus.Failed, reason, text, utcNow, userId);
        MarkAsModified(utcNow);
    }

    public void Renumber(int sequence, DateTimeOffset utcNow)
    {
        Sequence = sequence;
        MarkAsModified(utcNow);
    }

    public void Deliver(string? receiverName, OperationsPickupIdKind? idKind, string? idLast, string? signatureKey, string? photoKey, bool codeChecked, bool fromSheet, decimal cash,
        Guid userId, DateTimeOffset utcNow, IReadOnlyCollection<Guid>? invoices = null, bool codeUnconfirmed = false)
    {
        if (IsPickup)
        {
            throw new DomainException(OperationsDeliveryErrors.StopKindWrong);
        }

        if (IsDone)
        {
            throw new DomainException(OperationsDeliveryErrors.StopDone);
        }

        string name = receiverName?.Trim() ?? string.Empty;

        if (name.Length is 0 or > OperationsPickupRelease.NameMaxLength || name.Any(char.IsControl) || name.IndexOfAny(['<', '>']) >= 0)
        {
            throw new DomainException(OperationsDeliveryErrors.ReceiverRequired);
        }

        string? last = string.IsNullOrWhiteSpace(idLast) ? null : idLast.Trim().ToUpperInvariant();

        if ((idKind is null) != (last is null) || (idKind is { } kind && !Enum.IsDefined(kind))
            || (last is not null && (last.Length != OperationsPickupRelease.IdLastLength || !last.All(char.IsAsciiLetterOrDigit))))
        {
            throw new DomainException(OperationsPickupErrors.IdRequired);
        }

        if (cash < 0m || cash > 1_000_000m || decimal.Round(cash, 2) != cash)
        {
            throw new DomainException(OperationsDeliveryErrors.CashInvalid);
        }

        (Status, ReceiverName, IdKind, IdLast, SignatureKey, PhotoKey, CodeChecked, FromSheet, CashCollected, DoneUtc, DoneByUserId) =
            (OperationsStopStatus.Delivered, name, idKind, last, signatureKey, photoKey, codeChecked, fromSheet, cash, utcNow, userId);
        CollectedInvoices = cash > 0m && invoices is { Count: > 0 } ? string.Join(",", invoices.Take(10).Select(id => id.ToString("N"))) : null;
        CodeUnconfirmed = codeUnconfirmed && !codeChecked;
        MarkAsModified(utcNow);
    }

    public void Fail(string? reason, string? note, Guid userId, DateTimeOffset utcNow)
    {
        if (IsPickup)
        {
            throw new DomainException(OperationsDeliveryErrors.StopKindWrong);
        }

        if (IsDone)
        {
            throw new DomainException(OperationsDeliveryErrors.StopDone);
        }

        string? text = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (reason is null || !Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DeliveryFailures.Contains(reason, StringComparer.Ordinal)
            || (text is not null && (text.Length > NoteMaxLength || text.Any(char.IsControl) || text.IndexOfAny(['<', '>']) >= 0)) || (reason == "other" && text is null))
        {
            throw new DomainException(OperationsDeliveryErrors.ReasonRequired);
        }

        (Status, FailureReason, Note, DoneUtc, DoneByUserId) = (OperationsStopStatus.Failed, reason, text, utcNow, userId);
        MarkAsModified(utcNow);
    }
}
