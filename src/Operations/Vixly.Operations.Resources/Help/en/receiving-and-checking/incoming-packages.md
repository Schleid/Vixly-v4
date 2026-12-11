---
slug: incoming-packages
title: Check packages on the way
summary: Compare customer announcements with received packages and expected dates.
section: receiving-and-checking
order: 80
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels/incoming]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/IncomingPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsIncomingEndpoints.cs
updated: 2026-11-11
review: ok
---

The incoming list helps {brandName} follow packages customers announced before arrival. An expected date is useful for follow-up; it does not prove that the carrier delivered anything. Check the package record and supporting evidence before telling a customer that goods have reached the warehouse.

## Steps
1. Open **Incoming** from the parcels views. Choose the view that fits your question: expected packages, overdue packages or the other views offered.
2. Enter a tracking number or customer code in the search field. Use the carrier, warehouse and date filters to narrow the result, then choose **Search**.
3. Compare the tracking number, contents, expected date and warehouse. Do not use a shop order number in place of carrier tracking.
4. Read the received status and shipment association. Open the parcel link when one exists to review the actual warehouse record.
5. Use **Export (CSV)** only when you need a separate working copy of this filtered list. Keep that file private.

## What happens next
Follow up on overdue announcements using the company's missing-package procedure. An overdue date alone does not establish a loss. If the carrier split one order into several tracking numbers, check each announcement separately instead of treating them as one received box.

## Worked example
A customer announced a package expected tomorrow. Review its carrier, tracking number, customer and expected date in the incoming view. An announcement records what the customer expects; it does not establish that the warehouse has the box. Once the physical box arrives, reception scans the carrier label and links the received parcel through its actual record.

## If the next action is unavailable
A past expected date does not prove a warehouse loss. First verify the carrier's delivery claim and the receiving location, then search received and unidentified parcels. If the customer announces the same tracking number again, investigate the existing announcement before creating another operational record.

## On this screen
1. Carrier; 2. Warehouse; 3. Expected from.

[![Check packages on the way](/help/media/operations-v2/en-incoming-packages.png)](/help/media/operations-v2/en-incoming-packages.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
