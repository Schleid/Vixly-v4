---
slug: parcels
title: Find a package
summary: Search received packages and read the correct package record before acting.
section: receiving-and-checking
order: 70
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels, /staff/parcels/{parcelId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsParcelEndpoints.cs
updated: 2026-11-11
review: ok
---

Use the parcels list to find a package received by {brandName}. The carrier tracking number identifies its incoming delivery; the parcel ID identifies the warehouse record. Check both before discussing or changing a package. Two boxes for the same customer are still separate records.

## Steps
1. Open **Parcels**. Choose the relevant list view, such as all packages or unidentified packages.
2. Enter the parcel ID, tracking number or customer information supported by the search box, then choose **Search**. Narrow the warehouse when that choice is available.
3. Open the parcel ID in the results. Compare its tracking number, customer code, warehouse and shelf with the physical label.
4. Read its progress and every hold reason. Inspect the recorded condition, measurements and photographs when available. A package can have more than one hold.
5. Use only the actions offered for the correct package. Searching and opening a record do not receive, release, move or dispatch it.

## What happens next
If you cannot find it, check the spelling and selected warehouse before trying another list. An announcement may still be in the incoming list rather than the received parcels list. Do not create another warehouse record merely to make a search result appear.

## Worked example
A customer gives you a carrier tracking number. Search it, open the matching parcel ID and verify customer, receiving warehouse, current status and physical location. Read the history to distinguish receipt, checking, a hold and movement. Use the recorded shelf or current bundle to find the actual box. Open its shipment when the question concerns recipient, service or the combined shipment rather than that one parcel.

## If the next action is unavailable
A similar parcel number is not a match. Clear list filters or check the appropriate incoming/unidentified view before deciding a package is missing. The carrier number, warehouse parcel ID, shipment number and customer tracking number identify different things; keep the exact number when passing an investigation to a colleague.

## On this screen
1. Customer code; 2. The carrier tracking number; 3. Shelf.

[![Find a package](/help/media/operations-v2/en-parcels.png)](/help/media/operations-v2/en-parcels.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
