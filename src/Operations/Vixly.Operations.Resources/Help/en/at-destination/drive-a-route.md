---
slug: drive-a-route
title: Drive and record your delivery route
summary: Your routes show delivery work assigned to you by your company.
section: at-destination
order: 60
permissions: [ops.delivery.drive]
conditions: []
routes: [/staff/drive]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DrivePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryStopForms.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/StopWayLinks.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DriveQueueText.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeliveryEndpoints.cs
updated: 2026-12-10
review: ok
---

Your routes show delivery work assigned to you by {brandName}. Record what happened at each stop, including an unsuccessful visit.

## Steps
1. Open **My routes** and select your assigned route. Review stops and collection amounts before leaving.
2. Use **Navigate** to open the stop in your map app. At the address, compare the recipient and parcel labels with the stop record. If the stop was not on the map, **Place on map**, then **Use where I stand** at the door and **Save the place**.
3. For a successful stop, enter **Received by** and the requested delivery code, identity details, photograph and signature where required.
4. Collect exactly the displayed cash when collection is required. If payment cannot be made, record a failed stop with the appropriate reason.
5. Choose **Record as delivered** only for completed delivery, or **Record as not delivered** with the actual failure reason.
6. If changes wait on the phone, reconnect and confirm they were sent and accepted. Review unconfirmed codes and return failed parcels and collected money through the company process.

## What happens next
An offline entry is not confirmed until accepted. Each failed stop counts as a try and later handling follows the company's delivery settings.

## Worked example
At the stop, compare the address, intended receiver and parcel IDs before asking for the requested proof. Enter the receiver's name, obtain the receiver's own signature and any required photo or delivery code, and collect the displayed cash amount when applicable. If the person cannot pay or the address cannot be served, record the appropriate failed result and note instead of recording delivery. Reconnect and review any waiting phone entries before considering the route complete.

## If the next action is unavailable
Do not sign for the receiver or record a delivery to bypass a failed code. A result stored without a connection is not confirmed until sent and accepted. Each failed attempt affects the company's subsequent pickup/return process. Hand back undelivered parcels and the actual collected cash; neither disappears when the phone page is closed.

## On this screen
1. Received by; 2. ID shown National ID card Passport Driving licence Other ID; 3. Its last 4 characters.

[![Drive and record your delivery route](/help/media/operations-v2/en-drive-a-route.png)](/help/media/operations-v2/en-drive-a-route.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
