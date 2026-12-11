---
slug: delivery-settings
title: Delivery settings
summary: Delivery settings define how your company records home delivery, the proof it asks for, and the choices after unsuccessful attempts.
section: setting-up
order: 200
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/delivery]
related: [pickup-settings, payment-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliverySettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DriverNearbySettingsPanel.razor
updated: 2026-12-10
review: ok
---

Delivery settings define how {brandName} records home delivery, the proof it asks for, and the choices after unsuccessful attempts. Review the company’s working procedure before making changes. These settings prepare delivery work; they do not create a route, assign a driver or record a completed handover.

## Steps
1. Open **Delivery settings** and review **How drivers record their stops**. Read each recording method before selecting one where editing is allowed.
2. Review **Proof at the door** and its hint, then select the intended proof choices.
3. Under **Failed deliveries**, review **Tries before giving up** and what should happen after the configured attempts.
4. Review **Payment**, including **Take cash on delivery**, and read the cash-handling explanation.
5. Check **Email customers when their shipment goes out for delivery** and choose **Save** if the page provides the button.
6. Under **Driver nearby**, choose **Tell the customer when the driver is close**, the **Minutes before arrival** (2 to 30) and **By email**, **By text** or **By text and email**, then **Save the driver nearby notice**. The customer is told once per stop, for deliveries and door pickups, when the stop's address is on the map.

## What happens next
Read the result and reopen the form to verify the recorded choices. A delivery attempt and a successful handover are different outcomes. Staff must still record the actual result and proof in the delivery workflow. Selecting cash collection here does not itself receive money or settle a customer’s invoice.

## Worked example
Choose whether drivers record stops on a phone or from a signed run sheet. Select the required door proof, whether to notify customers when the route leaves, whether cash collection is allowed and how repeated failed visits should end. Check that planning and driver screens reflect this policy before assigning a live route.

## If the next action is unavailable
With cash on delivery off, an unpaid shipment is not eligible merely because a driver is available. A run-sheet signature is collected on paper; a requested delivery photo needs the phone workflow. Failed-attempt settings control later handling, so choose them before staff start repeatedly retrying a stop.

## On this screen
1. On a phone page, as they go (drivers sign in); 2. On the printed run sheet; staff enter the results afterwards; 3. A signature.

[![Delivery settings](/help/media/operations-v2/en-delivery-settings.png)](/help/media/operations-v2/en-delivery-settings.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
