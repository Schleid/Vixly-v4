---
slug: inspection-queue
title: Work the compliance inspection queue
summary: Open a selected parcel, start the inspection and record what you found.
section: receiving-and-checking
order: 50
permissions: [ops.inspection.perform]
conditions: []
routes: [/staff/inspection/queue, /staff/inspection/queue/{inspectionId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionQueuePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionWorkPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionOutcomeForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionWorkEndpoints.cs
updated: 2026-11-11
review: ok
---

The compliance queue contains packages selected for further checking at {brandName}. It is separate from the station that records weight, size and condition. Read why a package was selected and the restrictions that apply to its destination before opening it.

## Steps
1. Open **Inspection queue**. Find the parcel by its ID or use the warehouse filter, then open the parcel entry.
2. Compare the package identity and declaration. Read **What the list says for this destination** for the destination shown.
3. When you actually begin opening and inspecting the box, choose **Start the inspection**. Do not start unrelated inspections merely to remove them from the waiting list.
4. Record the listed items actually found, the outcome, notes and photographs of the contents. Distinguish what you observed from what the customer declared.
5. For a customer hold, explain **What the customer must do** in words the customer can follow. Complete any relevant fee and contact details.
6. Choose **Record the outcome** after checking the result.

## What happens next
Read the saved outcome and remaining holds. Before disposal, record the customer call and follow the company's policy; disposal requires the approval described on the screen. Recording an outcome is not permission to dispose of the package immediately.

## Worked example
A declared battery triggers a compliance review. Open the selected queue entry and compare its parcel ID, declaration and destination-specific restrictions with the physical box. Start the inspection when opening the box. In the outcome form, record what was found, the required evidence and the appropriate outcome, including the requirement that must be satisfied for a restricted item. Read the saved status before returning the box to normal storage.

## If the next action is unavailable
A physical measurement check is not this compliance decision. An item absent from the suggested list is not automatically acceptable: use the applicable company and carrier guidance. A refused parcel awaiting disposal remains a controlled hold until the required separate decision is made. Do not choose an acceptable result merely to clear the queue.

## On this screen
1. Passed; 2. Notes; 3. The customer must Documents needed Permit needed Value to confirm Fee to pay.

[![Work the compliance inspection queue](/help/media/operations-v2/en-inspection-queue.png)](/help/media/operations-v2/en-inspection-queue.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
