---
slug: customs
title: Record a customs update
summary: Record customs decisions that actually apply to cargo handled by your company.
section: at-destination
order: 20
permissions: [ops.customs.record]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Arrivals/GetOperationsArrival/GetOperationsArrivalUseCase.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: ok
---

Record customs decisions that actually apply to cargo handled by {brandName}. A warehouse arrival does not itself mean customs clearance.

## Steps
1. Open the arrival for the intended dispatch and warehouse.
2. Find **Customs** where the warehouse handles customs work.
3. Choose **For** carefully: the whole dispatch or the specific object offered. Check the number before applying a broad update.
4. Choose the actual **Step** from the displayed options.
5. For a held result, enter **Line for the customer (held only)** with a clear customer-facing explanation that is appropriate to share.
6. Choose **Record** and review the affected records and their current state. Do not record clearance based on a guess or a planned decision.

## What happens next
Customs-held parcels cannot be collected or forwarded until cleared. Clearing customs does not settle charges or remove other release conditions.

## Worked example
The customs decision concerns one received bundle still at this warehouse. Open that arrival, choose that bundle as the scope and select the actual customs step. If it is held, provide the customer-facing explanation in the held-message field. Choose the entire dispatch only when the real decision covers its applicable cargo; do not use a broad scope because it is faster than checking the number.

## If the next action is unavailable
Customs updates apply to cargo received here and still here, not boxes that have not arrived or have already moved onward. A held item cannot be collected or forwarded until cleared. Clearing customs does not pay destination charges or remove another hold, and recording a step is not a request for authorities to perform it.

## On this screen
1. Step With customs Cleared Held; 2. For The whole dispatch; 3. Line for the customer (held only).

[![Record a customs update](/help/media/operations-v2/en-customs.png)](/help/media/operations-v2/en-customs.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
