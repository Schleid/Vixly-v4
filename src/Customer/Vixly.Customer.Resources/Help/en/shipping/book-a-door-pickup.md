---
slug: book-a-door-pickup
title: Book a door pickup
summary: Ask the company to collect your goods at your address on one of its pickup dates.
section: shipping
order: 40
permissions: []
conditions: [door_pickup]
routes: [/customer/pickups]
related: [create-a-shipment]
sources:
  - src/Customer/Vixly.Customer.Web/Components/Portal/PickupFormPage.razor
  - src/Customer/Vixly.Customer.Web/Components/Portal/PickupsPage.razor
  - src/Customer/Vixly.Customer.Web/Portal/CustomerPickupEndpoints.cs
updated: 2026-12-02
review: ok
---

{brandName} can collect your goods at your address on set days. You book the pickup for one of your shipments, and the price is shown before you book.

## Steps
1. Open **Pickups** and choose **Request a pickup**.
2. Check the **Postal code** of the address where the goods are and choose **Find pickup dates**. You see the pickup hours, the price and the booking deadline for your area.
3. Choose a **Pickup date**. A date marked **Full** cannot be booked.
4. Set **Goods ready from**, choose the **Shipment** the goods belong to, and check the address and the **Phone on the day**.
5. If the form offers **Pieces by kind (optional)**, you can say how many of each kind. Enter the number of **Pieces** and **What we pick up**, then choose **Book the pickup**.

## What happens next
You get an email with the pickup number, the date, the hours and the address. Have the goods ready and someone at the address. Your pickups show on the **Pickups** page; you can cancel one with **Cancel pickup** until its booking deadline.

After the pickup, the list shows it as picked up or missed. The pickup fee is added to your shipment’s invoice, with a missed-pickup fee when the goods were not ready or no one was there.

## Worked example
Your company picks up on Tuesdays, books until the day before at 17:00 and charges 15.00 per pickup, free from 3 pieces. You book Tuesday for 3 boxes on Sunday evening: the pickup is free.

## If the next action is unavailable
If no area serves your postal code, bring your goods to one of the company’s warehouses. If no shipment is listed, create the shipment first. After the booking deadline, contact the company to change a pickup.

[![Book a door pickup](/customer/help/media/v2/en-pickup.png)](/customer/help/media/v2/en-pickup.png)

Fictional example. Use the address and details in your own account. Select the image to enlarge it.
