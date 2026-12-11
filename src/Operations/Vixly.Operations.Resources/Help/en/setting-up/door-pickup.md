---
slug: door-pickup
title: Door pickup areas and calendar
summary: Set up where your company picks up goods at the sender’s address, on which days, and what a pickup costs.
section: setting-up
order: 205
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/door-pickup]
related: [delivery-settings, pickup-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/CollectionAreaPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Site/SitePickupPage.razor
updated: 2026-12-02
review: ok
---

{brandName} can pick up goods at the sender’s address. You decide where, on which days and for how much, and the company website shows a **Pickup calendar** so customers see the next dates for their postal code. Door pickup is part of some plans only; without it this page does not appear.

## Steps
1. Open **Door pickup**. Tick **Offer door pickup**. Tick **The driver collects the pickup fee at the door** if your drivers take the fee in cash; otherwise it goes on the shipment's invoice. Choose **Save**. Until at least one area is in use, the website shows nothing.
2. Choose **New pickup area**. Give it a name your customers recognise, such as a county or a neighbourhood, and choose the **Warehouse the goods go to**.
3. Under **Postal codes**, enter the codes the area serves, separated by commas or one per line. A code ending with * covers every code that starts the same way. Use **Cities** only where addresses have no postal code. An address can belong to one area only, so two areas in use cannot share a code.
4. Tick the **Pickup days**, then set the pickup hours with **From** and **Until**.
5. Set the cut-off with **Book this many days before** and **Book by**. With 1 day and 17:00, a Tuesday pickup can be booked until Monday at 17:00, in your company’s time zone. Optionally limit **Pickups per day**.
6. Choose the **Fee**: **Free**, **Per pickup** or **Per piece**, with its **Amount**. You can make it free above a number of pieces with **Free from this many pieces**, and add a **Missed-pickup fee**. Choose **Save**.
7. On the saved area, use **Extra and blocked dates** to add a date outside the usual days or to block a holiday, then **Add the date**.

## What happens next
The website menu gains a link to the **Pickup calendar**. A visitor types a postal code and sees the area, its hours, the cut-off, the price and the dates still open for the next eight weeks. A postal code outside every area is told so, with a link to contact you.

## Worked example
A company picks up in Broward County every Tuesday and Thursday between 9:00 and 17:00, books until the day before at 17:00, and charges 15.00 per pickup, free from 3 pieces. It enters the codes 330* and 333*, blocks Thanksgiving, and adds an extra Saturday before Christmas.

## If the next action is unavailable
Untick **This area is in use** to stop offering an area without losing it. If a save is refused because a code is already served, change or stop the other area first. Changing a fee never alters pickups already booked: the price is fixed when the customer books.

[![Door pickup](/help/media/operations-v2/en-door-pickup.png)](/help/media/operations-v2/en-door-pickup.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
