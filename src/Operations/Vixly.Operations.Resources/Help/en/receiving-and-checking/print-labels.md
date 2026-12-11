---
slug: print-labels
title: Print the shipping labels waiting
summary: Find cleared packages whose shipping labels still need printing.
section: receiving-and-checking
order: 20
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels/labels]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/LabelsToPrintPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShippingLabelEndpoints.cs
updated: 2026-11-11
review: ok
---

The labels list shows packages waiting for a shipping label at {brandName}. This is different from the identification label attached when the box arrives. A shipping label follows the onward shipment instructions; printing it does not itself dispatch or deliver the package.

## Steps
1. Open **Labels to print** from the parcels views. Select the warehouse when the filter is offered and apply the search.
2. Read the package ID and customer code. Confirm that you are working with the correct physical box before attaching any label.
3. Where a warehouse printer is offered, choose it under **Print the label on** and choose **Print the shipping label**. Use **Download to print (PDF)** when the page offers a PDF for printing on your device.
4. Use **Print them all** only after selecting the intended warehouse and printer and checking the packages in that batch.
5. Check the actual printed labels, attach each to its matching box and review the result shown on the page.

## What happens next
A package may remain unavailable for labelling while another requirement is outstanding. Check its record rather than repeatedly requesting labels. If shipment instructions change, previously printed shipping labels may need replacing; compare the current instructions before using an older label.

## Worked example
Use the waiting shipping-label list after a parcel has been checked and cleared. Select the warehouse and the shipping-label printer, then print the eligible parcel's label or the offered batch. Compare parcel ID, customer and service on each physical label before attaching it. The small dock identification label and the shipping label serve different purposes and may use different printers and paper sizes.

## If the next action is unavailable
A parcel on hold, awaiting inspection, outside a shipment or lacking the required payment arrangement may not have a shipping label yet. Solve that condition in its own workflow; printing does not clear it. If a printer failed after the request, verify what physically printed before repeating a batch to avoid attaching duplicate or mismatched labels.

## On this screen
1. Print the label on; 2. Print them all.

[![Print the shipping labels waiting](/help/media/operations-v2/en-print-labels.png)](/help/media/operations-v2/en-print-labels.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
