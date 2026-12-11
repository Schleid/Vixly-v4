---
slug: door-pickups
title: Door pickups
summary: See, book, move and cancel the pickups at senders’ addresses.
section: at-the-counter
order: 95
permissions: [ops.door_pickups.manage]
conditions: []
routes: [/staff/pickups/, /staff/pickups/new]
related: [door-pickup, shipments-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupFormPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDoorPickupDeskEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Components/Delivery/PickupStopItem.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveriesPage.razor
updated: 2026-12-02
review: ok
---

{brandName} picks up goods at the sender’s address in its pickup areas. Customers book on their account; you can also book for them, for example on the phone. This page lists every pickup by date so the team knows where to go.

## Steps
1. Open **Door pickups**. The list shows the next two weeks. Change **From** and **To**, choose an area if you have several, and choose **Show**.
2. Each line gives the pickup number, the date and hours, the customer and the shipment, the address and the phone for the day, the goods and the **Price** fixed when it was booked.
3. To book for a customer, choose **Book a pickup for a customer**. Enter the **Customer number or email** and, if the goods are not at the customer’s home address, the **Postal code of the pickup**, then choose **Find**.
4. Pick the **Pickup date**, the time the goods are ready under **Goods ready from**, the **Shipment** they belong to, the address, the **Phone on the day**, the number of **Pieces** and **What we pick up**. Choose **Book the pickup**.
5. To change the date of a requested pickup, enter the **New date** and choose **Move**. To cancel it, enter the **Reason** and choose **Cancel pickup**.

## What happens next
The customer gets an email when a pickup is booked, moved or cancelled, with a link to their pickups. A date that reached its pickups-per-day limit shows as **Full**. Staff can move or cancel a pickup after the booking deadline; customers cannot, and are asked to contact you.

## On a route and back at the warehouse
1. In **Home delivery**, the list **Door pickups waiting for a route** shows the pickups not on a route yet. Tick them when you plan a route of the same date; a route can carry pickups only, or pickups and deliveries.
2. On the route, the driver records each pickup with **Save as picked up** (who handed the goods over and the pieces taken) or **Save as missed** (why). When the driver collects the fee at the door, the form shows the amount; tick **Not paid at the door** if the customer cannot pay. The run sheet lists the pickups too.
3. When the driver is back, show **To receive**, choose **Receive** for each pickup, then **Add the pieces at the counter** to put them in the shipment.
4. The pickup fee, for the pieces taken, and the missed-pickup fee when the goods were not ready or no one was there, go on the shipment's invoice. The shipment waits for its pickups before it is final.

## Worked example
A customer calls on Monday at 18:00, after the deadline for Tuesday. You book the pickup for Thursday, the next open date, for 2 pieces of household goods. The price follows the area: 15.00 per pickup.

## If the next action is unavailable
*No pickup area covers this address* means the postal code is outside every area in use; check the areas in Settings → Door pickup. If the customer has no shipment leaving from the area’s warehouse, create the shipment first. This page needs the right to book door pickups, and appears only while your plan includes door pickup.

[![Door pickups](/help/media/operations-v2/en-door-pickups.png)](/help/media/operations-v2/en-door-pickups.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
