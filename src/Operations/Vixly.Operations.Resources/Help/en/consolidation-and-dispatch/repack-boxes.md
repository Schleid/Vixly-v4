---
slug: repack-boxes
title: Prepare a repack box
summary: A repack box holds packages from a consolidated shipment at your company.
section: consolidation-and-dispatch
order: 30
permissions: [ops.bundles.manage, ops.bundles.fill]
conditions: []
routes: [/staff/bundles/boxes, /staff/bundles/boxes/{boxId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/RepackBoxesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/RepackBoxPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsBundleEndpoints.cs
updated: 2026-11-11
review: ok
---

A repack box holds packages from a consolidated shipment at {brandName}. Follow the shipment's selected consolidation method.

## Steps
1. Open the consolidated-shipments view from bundles and find the shipment.
2. Check its consolidation method. When the change control is offered, change it only before packing has begun.
3. For a shipment set to repack, choose **Start the box** when offered, or open its existing box number.
4. Compare the expected parcel list with the physical packages. Scan each package using **Scan a parcel** and **Add**.
5. Check the inside count and remove incorrect contents both physically and in the record when that action is offered.
6. When complete, enter the actual packed weight and dimensions, choose **Close**, and use **Print label** for the box label.

## What happens next
The closed box is ready for the matching bundling workflow. A parcel's shelf or bundle location helps find it; it does not prove it is inside this box.

## Worked example
Open the consolidated shipment that is travelling by repack. Start its box and scan the expected parcels into that box, checking inside versus total as you work. If a parcel is still shown on a shelf, locate it and verify its ID before scanning. Weigh and measure the completed outer box, close it and use its box barcode in the next bundling step.

## If the next action is unavailable
Keeping original parcels together and repacking into a new outer box are different consolidation methods. Change the method only while the offered change is still allowed. A parcel already boxed or bundled cannot be reassigned by pretending it belongs to another shipment. Closing the outer box does not itself dispatch its contents.

## On this screen
1. Scan a parcel; 2. Add; 3. Gross weight (lb).

[![Prepare a repack box](/help/media/operations-v2/en-repack-boxes.png)](/help/media/operations-v2/en-repack-boxes.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
