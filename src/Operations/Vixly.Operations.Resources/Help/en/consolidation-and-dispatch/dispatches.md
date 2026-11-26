---
slug: dispatches
title: Prepare and dispatch bundles
summary: A dispatch groups closed bundles travelling together for your company.
section: consolidation-and-dispatch
order: 40
permissions: [ops.dispatches.manage]
conditions: []
routes: [/staff/dispatches, /staff/dispatches/{dispatchId:guid}]
related: [dispatch-documents, bundles, receive-an-arrival]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchLegsPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDispatchEndpoints.cs
updated: 2026-11-11
review: ok
---

A dispatch groups closed bundles travelling together for {brandName}. Record planning, manifesting and actual movement as different steps.

## Steps
1. Open the dispatch list and create the intended route with its origin, destination, service and cutoff.
2. Open the dispatch and add matching closed bundles using **Scan or type a bundle number** and **Add** or the offered candidates.
3. Review the bundle list. Add transport legs with the correct carrier, places, references and times in the displayed time zone.
4. Before **Close and manifest**, verify at least one bundle and one leg and check the transport documents.
5. Record each leg's actual departure and arrival through its offered controls when those movements happen.
6. If cancellation is offered before departure, use **Cancel the dispatch** with the real reason; check that the bundles are available again before planning another dispatch.

## What happens next
Manifesting locks the bundle list. It does not mean the vehicle has left or that the destination has received the packages.

## Worked example
Plan a dispatch from MIA to the intended PAP destination for one service. Add only matching closed bundles, then add the actual transport legs with carrier, places, reference and planned times. Close and manifest after checking contents and documents. When the first vehicle actually leaves, record the departure with its real time. Record later leg movements separately from the destination warehouse's receiving scan.

## If the next action is unavailable
The dispatch needs at least one bundle and one leg before closing. A manifested bundle cannot casually be changed as if it were still loose packing stock. Enter times in the displayed company time zone. Cancelling before departure frees its bundles; it is not the same as recording a delivery failure after travel.

## On this screen
1. Carrier No carrier (own truck); 2. Mode Air Ocean Ground; 3. Departs.

[![Prepare and dispatch bundles](/help/media/operations-v2/en-dispatches.png)](/help/media/operations-v2/en-dispatches.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
