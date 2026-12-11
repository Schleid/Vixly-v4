---
slug: company-shipments
title: Company shipments
summary: A shipment the company sends for itself is priced, then cleared as company use by someone else.
section: at-the-counter
order: 40
permissions: [ops.company_shipments.send, ops.company_shipments.approve]
conditions: []
routes: []
related: []
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Counter/FindOperationsCounterCustomers/FindOperationsCounterCustomersUseCase.cs
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/CreditRequestsPage.razor
updated: 2026-11-08
review: ok
---

A company shipment is one {brandName} sends for itself, such as equipment for a hub. It leaves from the company's own account, never a person's, so nobody is billed. It is priced like any shipment, because customs and the commercial invoice need real values, then cleared in full as company use. Someone else, who approves company use for the whole company, decides.

## Steps
1. In **Customer drop-off**, type the company's own phone number, the one in **Company** → **Profile**, and choose **Find**. The company's own account opens, marked **Company shipment**. Only people who may send company shipments find it this way; for everyone else the number finds customers as usual.
2. Create the shipment as usual: destination, recipient (the person who receives it), service, then weigh and measure each parcel.
3. When the shipment is final, write the reason under **Company use** and choose **Request company use**.
4. The approver opens **Credits to approve** and approves or refuses it. Nobody approves a company shipment they made or asked for.

## What happens next
If the company phone changes, the new number works once someone opens **Company** → **Profile**.

Until it is approved, the shipment waits like an unpaid one and cannot be bundled. Once approved, nothing is owed: it gets its tracking number and moves like a paid shipment. Company shipments are left out of sales and listed in the **Company shipments** report, with their carrier cost, and they count toward the plan's shipments each month.

## Worked example
Use the company's own customer account when the company is sending goods for itself. Enter and price the actual boxes through the counter workflow, then submit the company-use clearance to the separate deciding person. Check that the clearance is approved before treating the shipment as cleared for that purpose.

## If the next action is unavailable
Company use is not a zero-value customer shipment or an excuse to bypass declaration and inspection. The sender and approver have different jobs. A request waiting for approval is not a payment or permission to dispatch, and choosing an employee's personal account does not create a company shipment.

## On this screen
1. Weight (lb); 2. Contents; 3. Value (USD).

[![Company shipments](/help/media/operations-v2/en-company-shipments.png)](/help/media/operations-v2/en-company-shipments.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
