---
slug: hub-bundles
title: Hub bundles
summary: A hub bundle carries a whole hub area in one unit, and refuses what belongs to another area.
section: consolidation-and-dispatch
order: 10
permissions: [ops.bundles.manage, ops.bundles.fill]
conditions: []
routes: []
related: [branches-and-warehouses, forwarding-from-a-hub]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/NewBundleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/FillBundlePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/InnerBundlesPanel.razor
updated: 2026-11-05
review: ok
---

A hub bundle carries everything {brandName} sends to one hub's area as one unit: loose parcels for the hub and its towns, and closed bundles for the towns. It travels to the hub, where it is opened and its contents are sorted. The scan refuses anything for another area and names the town and the hub that serves it, so a parcel does not ride to the wrong hub.

## Steps
1. Check that each town names its hub in **Served through**, in **Locations**. A town not served through the hub is not in its area.
2. In **Bundles**, under **New bundle**, choose the warehouse that receives the packages. In **Destination**, choose the hub's area under **Hub areas**, then the service and the size policy, and choose **Open bundle**.
3. Choose **Fill a bundle** and scan each parcel for the area. A parcel for another area is refused with the town and its hub named.
4. To send a town's parcels as one unit, make a bundle for that town first, close it, then scan its number into the hub bundle. A repack box for a town goes into that town's bundle first.
5. While the hub bundle is open, a bundle inside comes out with **Take the bundle out** under **Bundles inside**.
6. Close the hub bundle with its weight and size, and put it on a dispatch to the hub.

## What happens next
At the hub, the hub bundle opens as it is scanned. Bundles inside stay closed and wait on **To forward**, like the parcels for the towns. A bundle inside never goes on a dispatch of its own before it reaches the hub.

## Worked example
Choose the hub area the unit should serve and scan only parcels, boxes or eligible closed inner bundles belonging to that area. Review the nested contents before closing the outer hub unit. Keep the inner and outer identifiers distinct so the destination hub can receive, open and sort what continues onward.

## If the next action is unavailable
A hub bundle is not an unrestricted container for unrelated destinations. A refused inner unit should stay physically out. Scanning its contents again as loose parcels can conflict with their existing packing; follow the offered nested-unit workflow and verify the last result.

## On this screen
1. Warehouse MIA · Demo receiving warehouse PAP · Port-au-Prince pickup point; 2. Destination PAP · Port-au-Prince pickup point; 3. Service Air standard.

[![Hub bundles](/help/media/operations-v2/en-hub-bundles.png)](/help/media/operations-v2/en-hub-bundles.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
