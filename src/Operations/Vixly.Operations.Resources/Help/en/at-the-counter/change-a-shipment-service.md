---
slug: change-a-shipment-service
title: Change a shipment’s service
summary: Review the route and change the service while its packages remain at origin.
section: at-the-counter
order: 60
permissions: [ops.shipments.manage]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShipmentEndpoints.cs
  - src/Operations/Vixly.Operations.Application/UseCases/Shipments/ChangeOperationsShipmentService/ChangeOperationsShipmentServiceUseCase.cs
updated: 2026-11-11
review: ok
---

Use the shipment record to change the onward shipping service for {brandName}. A service change affects the journey of the shipment, not the carrier that originally delivered a box to the mailbox. Check the customer's instructions and the physical progress before making the change.

## Steps
1. Open the shipments desk and find the intended shipment. Confirm its customer, origin, destination and recipient.
2. Review every parcel and its current progress. The service control is available only while all parcels are still at origin; do not assume a shipment can be changed because one box remains there.
3. Read the current service and choose the intended replacement in **Service** when the form is offered.
4. Recheck the choice with the customer's instructions, then choose **Change the service**.
5. Read the result and reopen the shipment details to confirm the service now recorded.

## What happens next
Previously printed shipping labels return to the labels-to-print work when the service changes. Replace affected labels before using them on the boxes. The action does not physically move the packages or establish that money has been collected. If the change is refused or the form is absent, review the shipment's current stage and follow the company's exception process.

## Worked example
A customer asks to move an eligible shipment from air standard to another offered service. Open the shipment, verify its origin and destination, then review the service-change choices and recalculated amount shown. Confirm the requested service before saving. Recheck the saved service, price result and any changed payment requirement; do not describe a requested change as complete until the record reflects it.

## If the next action is unavailable
The form is available only while the built-in shipment and parcel conditions permit changing service. Boxes that have advanced beyond the allowed origin stage cannot be treated as a new open shipment to bypass that restriction. If the requested service is not offered for the route, stop and resolve the route/service question rather than changing a different field.

## On this screen
1. Details; 2. Parcels; 3. Costs and profit.

[![Change a shipment’s service](/help/media/operations-v2/en-change-a-shipment-service.png)](/help/media/operations-v2/en-change-a-shipment-service.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
