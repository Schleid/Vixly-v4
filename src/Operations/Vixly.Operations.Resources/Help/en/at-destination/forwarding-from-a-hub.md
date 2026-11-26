---
slug: forwarding-from-a-hub
title: Forwarding from a hub
summary: At the hub, a hub bundle is opened and sorted, and what goes on waits on To forward.
section: at-destination
order: 10
permissions: [ops.bundles.manage, ops.bundles.fill, ops.arrivals.receive]
conditions: []
routes: [/staff/forward]
related: [hub-bundles]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/ForwardPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
updated: 2026-11-05
review: ok
---

At a {brandName} hub, a hub bundle is opened and sorted. A parcel for the hub arrives as usual. A parcel for a town and a closed bundle for a town are in transit at the hub, and wait on **To forward** until they go on. A parcel goes on only inside a bundle, even alone, so every leg has a scan and a weight.

## Steps
1. In **Arrivals**, open the dispatch and scan the hub bundle. It is received and opened.
2. Scan each bundle and parcel that comes out of it. The page says whether it arrived, goes on to its town, or is a closed bundle that goes on.
3. A bundle inside for the hub itself is opened like any bundle that ends here: scan its parcels.
4. Choose **Finish receiving** when everything is scanned. A bundle or parcel not scanned is listed as missing.
5. In **To forward**, review what waits for each town. For the parcels, start a bundle for the town, scan them into it and close it.
6. Put the town's bundles on a dispatch to that town in **Dispatches**.

## What happens next
The customer sees the package in transit at the hub, then arrived and ready at the town. A package held by customs or on hold stays on **To forward** until it is released.

## Worked example
After receiving the arriving hub unit, open and sort the contents that end at the hub separately from those continuing to their final warehouses. Use the forwarding workspace to identify the onward destination and eligible next packing or dispatch action. Confirm the physical contents and current location before making the next transport handoff.

## If the next action is unavailable
Changing a destination's served-through hub does not relocate cargo already travelling. The original dispatch remains evidence of how the goods arrived; onward work is another movement. Do not mark a customer's final arrival merely because the outer unit reached an intermediate hub.

## On this screen
1. Type Box; 2. Size Free fill Target in weight; 3. Target (lb).

[![Forwarding from a hub](/help/media/operations-v2/en-forwarding-from-a-hub.png)](/help/media/operations-v2/en-forwarding-from-a-hub.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
