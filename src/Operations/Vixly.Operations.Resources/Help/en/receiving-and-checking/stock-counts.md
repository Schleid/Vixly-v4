---
slug: stock-counts
title: Count undeclared packages on the shelves
summary: Compare the undeclared package list with boxes physically present at the warehouse.
section: receiving-and-checking
order: 90
permissions: [ops.parcels.assign]
conditions: []
routes: [/staff/parcels/counts/, /staff/parcels/counts/{countId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StockCountsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StockCountPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStockCountEndpoints.cs
updated: 2026-11-11
review: ok
---

Use a count to check the undeclared packages held by {brandName}. This count is not a general supplies inventory, and it does not declare that every shipment in the business has been checked. Work through the actual boxes and shelves rather than marking the list from memory.

## Steps
1. Open **Counts**. Choose the intended warehouse and **Start the count**, or continue its existing open count.
2. Read the package IDs and shelf information included in this count. Keep the count's scope in mind before walking the warehouse.
3. Scan or type a package ID and choose **Found** when the box is physically present. Compare its label before recording it.
4. Investigate a box you cannot find. Record **Missing** with a useful note only after checking the relevant location. Do not mark it found to complete the list.
5. Review every line and unresolved discrepancy. Choose **Close the count** when the screen allows it and all required checks are complete.

## What happens next
A count with missing packages needs the manager decision stated on the page. Closing records the count; it does not prove a missing box was recovered, assign its owner or release its holds. Follow the investigation notes and the company's next action for each discrepancy.

## Worked example
Begin a count for the undeclared-parcels area at one warehouse. Walk the shelves with the list and scan each parcel-ID label actually present. Mark found only after seeing that box. For an expected box you cannot locate, record missing and an investigation note. Review every line before closing; when a missing line remains, the Owner or an administrator handles closure. This count concerns undeclared customer packages, not packing supplies or all inventory.

## If the next action is unavailable
A scanner not recognizing the carrier tracking barcode may need the warehouse parcel-ID label instead. Do not mark an absent box found to balance the totals. A box found after a discrepancy was raised needs its record investigated; closing a count is not proof that the physical discrepancy was solved.

## On this screen
1. Scan or type the parcel ID; 2. Found; 3. Close the count.

[![Count undeclared packages on the shelves](/help/media/operations-v2/en-stock-counts.png)](/help/media/operations-v2/en-stock-counts.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
