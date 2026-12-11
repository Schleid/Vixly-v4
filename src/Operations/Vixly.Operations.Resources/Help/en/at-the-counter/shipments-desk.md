---
slug: shipments-desk
title: Use the shipments desk
summary: Find a shipment, compare its packages and open the available documents.
section: at-the-counter
order: 50
permissions: [ops.shipments.view]
conditions: []
routes: [/staff/shipments/, /staff/shipments/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShipmentEndpoints.cs
updated: 2026-11-20
review: ok
---

The shipments desk shows the onward journeys handled by {brandName}. A shipment groups instructions and packages; a carrier tracking number for an incoming box is a different identifier. Check the customer, route and recipient before answering a question about the shipment.

## Steps
1. Open **Shipments**. Choose the relevant view and narrow the warehouse, service or country where needed.
2. Enter the shipment number, customer code or recipient in the search field and choose **Show**.
3. Open the intended shipment. Compare origin, destination, recipient, service and status. Read any message that goods are still waiting for the customer's shipment instructions.
4. Review received and expected packages. Check holds, measurements and label state rather than assuming all announced boxes have arrived.
5. Open **Packing list (PDF)** or **Commercial invoice, pro forma (PDF)** when needed and offered. These documents are not a receipt proving payment.
6. Use **Export (CSV)** for a working copy of the filtered list, and keep the file private.

## What happens next
Opening a shipment does not change its service, settle its invoice or dispatch its boxes. Use the specific action and check its result. If a shipment is absent, check the view and filters before creating anything new or concluding that the goods are lost.

## Worked example
Find the shipment using its own number or customer and recipient information. Compare the service, origin, final destination, parcel count and current shipment state before opening documents. Drill into the parcel records when one box is missing or held; the shipment combines the work of several parcels. Export only after applying the intended list filters, so the working copy represents the question you are investigating.

## If the next action is unavailable
The shipment number, customer-facing tracking number and carrier parcel tracking number are different references. An open shipment may not yet have its final amount or tracking number. A booked shipment does not prove that every parcel has departed or been handed over. A shipment shows **Completed** once every parcel is delivered or collected, which only happens once it is paid or charged to the account; it then leaves **To send** for **Completed**. Use the detailed parcel histories to establish what actually happened.

## On this screen
1. Show; 2. Warehouse; 3. Service.

[![Use the shipments desk](/help/media/operations-v2/en-shipments-desk.png)](/help/media/operations-v2/en-shipments-desk.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
