---
slug: counter-drop-off
title: Take a customer drop-off
summary: Find the customer, choose the shipment and enter the boxes brought to the counter.
section: at-the-counter
order: 10
permissions: [ops.counter.serve]
conditions: []
routes: [/staff/counter/, /staff/counter/customers/{customerId:guid}, /staff/counter/shipments/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterCustomerPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCounterEndpoints.cs
updated: 2026-11-11
review: ok
---

Customer drop-off handles goods brought directly to {brandName}. It is different from a carrier delivery received at the warehouse dock. Find the customer first, then keep the shipment and its physical boxes together throughout the counter visit.

## Steps
1. Open **Customer drop-off**. Enter the customer's phone, email or code and choose **Find**. Confirm the customer before continuing.
2. Review their existing shipments. Open the intended shipment, or complete the offered new-shipment form with origin, final destination, recipient, service and parcel count. Read any selected insurance terms.
3. For each physical box, enter its actual measurements and the goods and value declared by the customer. Use the units and currency shown. Add the box once and check its identification label.
4. Compare the entered parcel count with the expected count. Resolve mistakes before entering the last parcel; completing the count finalizes the shipment and its amount.
5. Review the saved shipment and continue to the payment step offered for this customer.
6. Choose **Clear · next customer** before serving another customer.

## What happens next
Finalizing a counter shipment does not itself establish that payment was collected or that goods departed. Review the result and follow the cashier instructions. Do not use the previous customer's open form for the next person's boxes.

## Worked example
Ana brings two boxes for Marc in Port-au-Prince. Find Ana's customer record, check good standing, then choose the origin, pickup point or home-delivery address, recipient name and phone, service and parcel count of two. Open the shipment and enter each box separately. If it contains different goods, expand the additional-items section and enter item description, quantity, value per item and new/used condition. Two shirts valued at 15 each mean quantity 2 and unit value 15, not 30 per shirt. Obtain the customer's declaration/signature through the offered process before completing the final box.

## If the next action is unavailable
The last expected parcel finalizes the shipment, so add supplies, review insurance and resolve wrong measurements or the expected count before entering it. A suspended or otherwise non-good-standing customer cannot start another shipment or parcel. Finalization is not payment: read the resulting invoice and follow the cashier step. Check label output before clearing the visit for the next customer.

## On this screen
1. Destination Port-au-Prince pickup point · Port-au-Prince; 2. Service Air standard; 3. Number of parcels.

[![Take a customer drop-off](/help/media/operations-v2/en-counter-drop-off.png)](/help/media/operations-v2/en-counter-drop-off.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.

## On this screen — 2
1. Weight (lb); 2. Contents; 3. Value (USD).

[![Take a customer drop-off](/help/media/operations-v2/en-counter-drop-off-parcels.png)](/help/media/operations-v2/en-counter-drop-off-parcels.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
