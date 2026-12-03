---
slug: customer-screens
title: Use customer screens at the counter
summary: Prepare a separate customer-facing device and send only the current customer's work.
section: at-the-counter
order: 20
permissions: [ops.counter.serve, ops.payments.take]
conditions: []
routes: [/staff/screens]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Screens/ScreensPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Screens/ScreenSendPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsScreenEndpoints.cs
updated: 2026-11-11
review: ok
---

A customer screen lets a customer complete the offered payment or signature steps themselves at {brandName}. It is a separate customer-facing browser, not an extra staff workstation. Keep your staff session private and do not hand a signed-in staff browser to the customer.

## Steps
1. Open **Customer screens**. Review the screens already prepared for your warehouse before adding another one.
2. When setting up a new screen, choose its warehouse and give it a recognizable name. Use **Add and get its code** only for the intended physical device.
3. Open the customer-screen address shown on that device, in a browser with no staff session. Enter the pairing code shown by the setup page. Keep that code within the setup process.
4. At the relevant shipment or cashier step, check the customer and choose the intended screen when the send-to-screen controls are offered.
5. Let the customer complete their own choices. Check the result in the staff workflow; displaying a page is not proof that payment or signature finished.

## What happens next
Check what the screen is showing before the next customer uses it. Follow the clearing or completion actions supplied by the workflow, and do not leave the previous customer's work visible to someone else. An unpaired screen must finish setup before it can be used.

## Worked example
Name a tablet for its physical counter and selected warehouse, add it and obtain its pairing code. On that tablet, use a browser session that is not signed in as staff and enter the code at the displayed screen address. At the cashier or shipment, select the intended paired screen and send only the current customer's payment or declaration. The customer reads, pays or signs on that device; the clerk checks the resulting staff-side status.

## If the next action is unavailable
If the wrong visit is still displayed, clear the screen before serving another person. A new pairing code replaces the previous pairing; it is not another reusable staff login. Never put pairing codes in a published help image. Sending a payment page does not establish payment, and sending a declaration does not establish a completed signature.

## On this screen
1. Warehouse MIA · Demo receiving warehouse PAP · Port-au-Prince pickup point; 2. Name; 3. Add and get its code.

[![Use customer screens at the counter](/help/media/operations-v2/en-customer-screens.png)](/help/media/operations-v2/en-customer-screens.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
