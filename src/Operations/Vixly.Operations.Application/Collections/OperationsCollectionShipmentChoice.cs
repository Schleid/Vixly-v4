namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionShipmentChoice.cs
//
// PURPOSE:
// A shipment a pickup can be for.
//
// RESPONSIBILITIES:
// - Carry the id and the words shown
//
// IMPORTANT NOTES:
// - Open shipments of the customer leaving from the area’s warehouse
// =========================================================
public sealed record OperationsCollectionShipmentChoice(Guid Id, string Label);
