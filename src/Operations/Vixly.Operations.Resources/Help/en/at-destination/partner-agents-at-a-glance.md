---
slug: partner-agents-at-a-glance
title: Work as a destination partner agent
summary: Your partner workspace contains the destination work assigned by your company.
section: at-destination
order: 70
permissions: [ops.arrivals.receive, ops.customs.record, ops.pickup.release, ops.delivery.plan, ops.delivery.drive]
conditions: [partner_agents]
routes: []
related: [receive-an-arrival, customs, pickup-counter, plan-deliveries, drive-a-route]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/OperationsNavigation.razor
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
updated: 2026-11-11
review: ok
---

Your partner workspace contains the destination work assigned by {brandName}. The visible tasks depend on your role and partner warehouse.

## Steps
1. Sign in with your own account and confirm the warehouse you are working at.
2. Use arrivals to receive the physical bundles and parcels reaching that warehouse.
3. Record customs only where your workspace offers it and an actual customs update exists.
4. Use pickup for counter handovers, checking recipient proof, package identity and all release conditions.
5. Where delivery work is offered, plan routes or open your assigned routes and record actual stop outcomes.
6. Use cashier actions only when the company has enabled money handling at your partner warehouse. An absent action is not a reason to use someone else's account.

## What happens next
Keep origin reception, arrival receiving and customer handover distinct. Your workspace does not expose the company's unrelated customer, staff or setup work. Open the task's help link for the complete steps.

## Worked example
A destination partner begins with arriving cargo at the assigned partner warehouse, then handles customs, pickup or home-delivery work shown for that role. Follow the relevant task guide at each handoff. Receiving into a partner warehouse is not the same as origin carrier reception. Where partner money handling is enabled, use the offered destination cashier process before releasing goods.

## If the next action is unavailable
A reduced workspace is intentional: it is not a broken version of the owner console. Do not use a company-wide account to reach unrelated customers, staff or pricing. If the warehouse shown is wrong, resolve the assignment before recording physical receipt or handover. Keep the exact dispatch, parcel or shipment reference for coordination with the originating company.

## On this screen
1. FRONT OFFICE; 2. WAREHOUSE OPERATIONS.

[![Work as a destination partner agent](/help/media/operations-v2/en-partner-agents-at-a-glance.png)](/help/media/operations-v2/en-partner-agents-at-a-glance.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
