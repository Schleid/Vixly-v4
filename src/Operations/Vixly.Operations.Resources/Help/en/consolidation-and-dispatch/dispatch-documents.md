---
slug: dispatch-documents
title: Prepare dispatch documents
summary: Dispatch documents describe the cargo travelling for your company.
section: consolidation-and-dispatch
order: 50
permissions: [ops.dispatches.manage]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPapersPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDispatchEndpoints.cs
updated: 2026-11-11
review: ok
---

Dispatch documents describe the cargo travelling for {brandName}. Check the current dispatch before printing documents or handing them to a carrier.

## Steps
1. Open the dispatch record and compare origin, destination, service and included bundles.
2. Review **Shipments on this dispatch** and the house references for each shipment.
3. Complete the offered house-number and export-reference fields where applicable. Save changes with **Save**.
4. Review **Shipper’s letter of instruction**, consignee and handling information before preparing the instruction document.
5. Use **Dispatch manifest**, **Bundle manifest**, **House air waybills** or **Letter of instruction** for the document actually needed.
6. Compare document identifiers and package counts with the physical handover. Reopen the current document after relevant record changes rather than reusing an old download.

## What happens next
Documents report the recorded cargo and instructions. Downloading or printing them does not record departure, arrival, customs clearance or payment.

## Worked example
Verify the air leg's recorded master reference and each shipment's house number before producing the house waybills. Review consignee, export filing reference, attached-document selections and handling instructions in the dispatch paperwork area, then save. Compare the dispatch manifest's bundle and piece counts with the actual handover and use a bundle manifest for the corresponding unit, not an unrelated dispatch.

## If the next action is unavailable
An airline or its agent issues the master air waybill; the workspace records that reference and prepares the offered house documents. A previously downloaded PDF does not automatically update after changes. Printing the instructions does not record departure, approve customs or certify the carrier received the cargo.

## On this screen
1. Export filing reference (ITN); 2. Commercial invoice; 3. Handling instructions.

## Conditions on the house waybill
The Conditions box prints the company's conditions for the shipment's transport mode (air, ocean or ground), in the version in effect on the date the shipment was booked, with its version number. They are written and published under **Terms and privacy**. Until the company publishes them, the standard sentence prints.

[![Prepare dispatch documents](/help/media/operations-v2/en-dispatch-documents.png)](/help/media/operations-v2/en-dispatch-documents.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
