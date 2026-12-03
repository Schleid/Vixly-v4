---
slug: receive-packages-at-the-dock
title: Receive packages at warehouse reception
summary: Record a carrier delivery and scan the packages that physically arrive.
section: receiving-and-checking
order: 10
permissions: [ops.receiving.receive]
conditions: []
routes: [/staff/receiving, /staff/scan]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ReceivingPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ScanPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReceivingEndpoints.cs
updated: 2026-11-11
review: ok
---

Warehouse reception records the packages physically delivered to {brandName}. A customer announcement tells you what to expect; it is not a warehouse receipt. Keep each carrier delivery separate, and work at the warehouse where the boxes actually arrive.

## Before you start
Have the packages and their carrier labels in front of you. Check the selected warehouse and label printer before opening a delivery.

## Steps
1. Open warehouse reception and choose **Open the scan app**.
2. Check the warehouse and printer. Under **New delivery: who brought it?**, choose the carrier that brought this delivery, or the other-carrier choice. Continue an existing open delivery only when it is the same delivery.
3. Scan the tracking barcode on each package. Read the result before scanning the next one; a scan is not a full condition or compliance inspection.
4. Use **Damaged** for a visibly damaged package, following the company's receiving procedure.
5. When the carrier's delivery is finished, choose **Close and print the receipt**. Open **Print the receipt** and have the driver sign the receipt.

## What happens next
Check the warehouse receipt and arrange the next inspection step. Unidentified packages still need their owner established. Do not scan a box again merely because the customer has not yet chosen an onward shipment.

## Worked example
A UPS driver brings three boxes. Select your receiving warehouse and the correct label printer, open one UPS delivery, then scan each carrier tracking barcode once. Read each result and attach the returned parcel-ID label to that particular box. An unidentified result means the box still needs an owner; it is not an unsuccessful reception. Close the delivery only after all three physical boxes appear in its count. Print the warehouse receipt for the driver's signature and move the labelled boxes to inspection.

## If the next action is unavailable
If printing fails, keep the box with its recorded parcel number and solve the printer problem; scanning it again is not a printing command. If work was interrupted, continue the existing open delivery rather than opening a second delivery for the same unloading. If offline work is queued, wait until it is sent before closing. Do not treat a carrier scan as a completed physical or compliance inspection.

## On this screen
1. Amazon; 2. UPS; 3. FedEx.

[![Receive packages at warehouse reception](/help/media/operations-v2/en-receive-packages-at-the-dock.png)](/help/media/operations-v2/en-receive-packages-at-the-dock.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.

## On this screen — 2
1. Scan the carrier barcode; 2. Damaged; 3. Close and print the receipt.

[![Receive packages at warehouse reception](/help/media/operations-v2/en-receive-packages-at-the-dock-scan.png)](/help/media/operations-v2/en-receive-packages-at-the-dock-scan.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
