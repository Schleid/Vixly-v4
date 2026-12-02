namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionPieceKind.cs
//
// PURPOSE:
// One line of a door pickup's pieces by kind: one of the company's item types and how many (owner, 2026-12-02: optional).
//
// RESPONSIBILITIES:
// - Keep the item type, its name when booked, and the count
//
// IMPORTANT NOTES:
// - Stored as JSON on the request; the name is copied so a renamed item type does not change a booked pickup
// =========================================================
public sealed class OperationsCollectionPieceKind
{
    private OperationsCollectionPieceKind()
    {
        Name = string.Empty;
    }

    public OperationsCollectionPieceKind(Guid itemTypeId, string name, int count)
    {
        ItemTypeId = itemTypeId;
        Name = name;
        Count = count;
    }

    public Guid ItemTypeId { get; private set; }

    public string Name { get; private set; }

    public int Count { get; private set; }
}
