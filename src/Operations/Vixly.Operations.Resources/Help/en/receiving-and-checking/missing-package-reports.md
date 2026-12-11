---
slug: missing-package-reports
title: Review a missing-package report
summary: Read the tracking evidence, investigate lookalikes and use the answer controls offered.
section: receiving-and-checking
order: 100
permissions: [ops.parcels.view]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketPage.razor
  - src/Operations/Vixly.Operations.Application/Tickets/OperationsTicketDepartments.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsTicketEndpoints.cs
updated: 2026-11-11
review: ok
---

A missing-package report asks {brandName} to investigate a delivery the customer cannot find. Read the report before deciding that a warehouse package belongs to the customer. Similar tracking digits suggest something to check; they are not proof of ownership.

## Steps
1. Open the tickets desk and select the package topic and the relevant open-status or warehouse filters. Open the intended report.
2. Compare the customer's tracking number, carrier, message and proof of delivery. Check the reported receiving address and dates against the physical warehouse records.
3. Review suggested similar packages when offered. Open the relevant parcel and compare its label, sender and available photographs. Do not assign a package based only on a matching suffix.
4. If linking controls are offered, record the verification actually provided before linking the correct parcel.
5. When an answer form is offered, write a clear message explaining the evidence and next step, then choose **Send**. Select **Resolve the ticket** only when the issue is actually resolved.

## What happens next
Check the saved conversation and ticket status. Viewing a report does not answer it or close it. An unresolved carrier investigation should remain distinguishable from a box actually found and verified. Keep customer proofs and messages within the company's case handling process.

## Worked example
For a report saying the carrier delivered yesterday, compare the submitted tracking number, delivery date, destination address and supporting proof. Search likely unidentified packages and compare their actual labels and sender information. Read the ticket conversation before asking for information already supplied. Use the reply or parcel-link action only after establishing that it concerns this customer and this particular box.

## If the next action is unavailable
A lookalike is a lead, not proof of ownership. Do not assign another customer's parcel merely to close a ticket. Explain what was checked and what evidence is still needed. A ticket response does not itself receive a package, settle a claim or remove unrelated parcel holds.

## On this screen
1. Message; 2. Resolve the ticket; 3. Send.

[![Review a missing-package report](/help/media/operations-v2/en-missing-package-reports.png)](/help/media/operations-v2/en-missing-package-reports.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
