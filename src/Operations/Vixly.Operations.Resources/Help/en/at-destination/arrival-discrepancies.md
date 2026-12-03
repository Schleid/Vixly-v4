---
slug: arrival-discrepancies
title: Investigate missing and extra arrival cargo
summary: Discrepancies record cargo that did not match an arrival at your company.
section: at-destination
order: 30
permissions: [ops.arrivals.receive]
conditions: []
routes: [/staff/arrivals/discrepancies]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/DiscrepanciesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/DiscrepancyRows.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: ok
---

Discrepancies record cargo that did not match an arrival at {brandName}. Investigate the physical packages before deciding an outcome.

## Steps
1. Open **Discrepancies** and begin with **Open only**. Use **All** for older cases.
2. Compare the object number, discrepancy kind, dispatch and warehouse.
3. Check the receiving record, transport paperwork and physical storage area. A missed scan is not automatically a lost parcel.
4. For a line with resolution controls, choose **Outcome** that matches the investigation.
5. Enter **Note** explaining the evidence and action taken. Mark lost only for a missing item when that outcome is offered and confirmed.
6. Choose **Resolve** and check the updated state. Keep the case reference when passing follow-up work to another person.

## What happens next
A lost result can notify the customer according to company settings. Closing a discrepancy should describe what was established, not hide an unresolved mismatch.

## Worked example
A manifest expects two bundles but only one arrives. Investigate the missing bundle's number, dispatch, carrier handover and physical unloading area. If the second unit arrives later, receive it through the normal scan and inspect the updated discrepancy. If investigation establishes it is lost, choose the offered lost outcome with a factual note; use a resolved outcome only for the result actually established.

## If the next action is unavailable
Lost and resolved are different conclusions. A lost decision can write a customer exception and trigger a notice, so do not use it for an uninvestigated missed scan. Keep extra cargo separate until its origin is established. A closed discrepancy does not by itself transfer the physical goods into the correct location.

## On this screen
1. Outcome; 2. Note; 3. Resolve.

[![Investigate missing and extra arrival cargo](/help/media/operations-v2/en-arrival-discrepancies.png)](/help/media/operations-v2/en-arrival-discrepancies.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
