---
slug: fill-a-bundle
title: Scan packages into a bundle
summary: The filling station records which physical packages enter a bundle at your company.
section: consolidation-and-dispatch
order: 20
permissions: [ops.bundles.fill]
conditions: []
routes: [/staff/bundles/fill, /staff/bundles/{bundleId:guid}/fill]
related: [bundles, hub-bundles]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/FillBundlePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsBundleEndpoints.cs
updated: 2026-11-11
review: ok
---

The filling station records which physical packages enter a bundle at {brandName}. Always read each scan result before moving the next package.

## Steps
1. Open **Fill a bundle** and scan the bundle or box barcode in **Scan the bundle or box barcode**. Choose **Open**.
2. Check the opened bundle number, service and destination against its physical label.
3. Scan the parcel ID in **Scan a parcel** and choose **Add** or use the scanner's Enter action.
4. Read the result and **Last scan**. A wrong destination, unpaid shipment or hold can prevent adding the parcel.
5. Keep rejected parcels out of the physical bundle. Investigate any split-shipment warning before proceeding.
6. Use **Another bundle** before filling another bundle. Where a take-out action is offered, remove the physical parcel as well as correcting its record.

## What happens next
The bundle list and filled amount update after accepted scans. Scanning contents does not close or dispatch the bundle.

## Worked example
Open BD-DEMO-001 by its bundle barcode, then scan the warehouse parcel-ID label on each box going inside. After an accepted scan, compare the last-scan result and updated contents with the box in your hand. If you switch to another bundle, open that bundle first; continuing to scan on the previous screen records the wrong physical packing operation.

## If the next action is unavailable
Wrong service or destination, unpaid work and holds can refuse a scan. Do not put the refused box into the bundle and plan to fix the record later. A split-shipment warning needs a deliberate packing decision. Taking a parcel out of the record must be accompanied by physically removing it from the unit.

## On this screen
1. Scan a parcel; 2. Add; 3. Take out.

[![Scan packages into a bundle](/help/media/operations-v2/en-fill-a-bundle.png)](/help/media/operations-v2/en-fill-a-bundle.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
