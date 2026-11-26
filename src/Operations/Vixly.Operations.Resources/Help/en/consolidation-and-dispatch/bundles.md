---
slug: bundles
title: Build and close a bundle
summary: Bundles group eligible packages for transport at your company.
section: consolidation-and-dispatch
order: 10
permissions: [ops.bundles.manage]
conditions: []
routes: [/staff/bundles, /staff/bundles/{bundleId:guid}]
related: [fill-a-bundle, hub-bundles, repack-boxes]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/NewBundleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/BundlePage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Bundles/GetOperationsBundle/GetOperationsBundleUseCase.cs
updated: 2026-11-11
review: ok
---

Bundles group eligible packages for transport at {brandName}. Closing a bundle is a final packing step, not proof that it has departed.

## Steps
1. Open **Bundles** and use **New bundle** to choose warehouse, destination, service, type and size basis.
2. Enter the target in the displayed units where required and choose **Open bundle**.
3. Open the bundle and check its destination and service before handing it to the filling station.
4. Review its parcels and shipments after filling. Resolve rejected scans or mismatches before closing.
5. Weigh and measure the packed bundle. Enter its actual gross weight and dimensions in the displayed units, then choose **Close**.
6. Use **Print label** for its label. A closed bundle cannot be reopened or take more parcels; when offered, voiding requires a reason and a new bundle for repacking.

## What happens next
The closed bundle can be selected for a matching dispatch. Hub bundles have a separate guide for onward destinations and nested contents.

## Worked example
Group parcels for the same intended destination and service, then review the bundle's parcel and shipment list before closing. The target is a planning limit, not a substitute for weighing the packed unit. Enter the gross packed weight and all three dimensions when closing, then print and attach the bundle label. Keep the bundle number with the physical unit when handing it to dispatch.

## If the next action is unavailable
A closed bundle cannot be reopened or accept another parcel. If the contents are wrong, use the offered void workflow before it has advanced to a dispatch and prepare the corrected unit. A parcel refused during filling must remain physically outside the bundle. Closing packing is separate from manifesting or recording vehicle departure.

## On this screen
1. Gross weight (lb); 2. Length (in); 3. Width (in).

[![Build and close a bundle](/help/media/operations-v2/en-bundles.png)](/help/media/operations-v2/en-bundles.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
