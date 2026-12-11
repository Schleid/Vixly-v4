---
slug: plan-deliveries
title: Plan and settle home-delivery routes
summary: Delivery planning assigns waiting shipments to a route for your company.
section: at-destination
order: 50
permissions: [ops.delivery.plan]
conditions: []
routes: [/staff/delivery]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveriesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryRoutePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryStopPlacePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeliveryEndpoints.cs
updated: 2026-12-10
review: ok
---

Delivery planning assigns waiting shipments to a route for {brandName}. Planning, starting, recording stops and settling cash are separate steps.

## Steps
1. Open home delivery, choose the warehouse and review waiting shipments and payment indications.
2. Choose the day and driver, select the intended shipments and use **Plan the route**. For paper recording, follow the displayed named-driver option.
3. Open the route to review stops, reorder or remove them while those actions are offered. **Order the route** puts the stops from the closest to the farthest from the warehouse; a stop marked as not on the map goes last until you use **Place on map** and **Save the place**.
4. Use **Print the run sheet** when working with a run sheet. Choose **Start the route** when the driver actually leaves.
5. Record actual stop outcomes through the offered route workflow. Check any offline or unconfirmed-code warning rather than assuming delivery was accepted.
6. After the route, verify collected cash and required cashier payments. Use **Settle** with the actual cash handed in and explain any difference.

## What happens next
Starting marks parcels out for delivery and can notify customers. Settlement must reflect actual returns, stop results and money; it is not another payment collection.

## Worked example
Choose the warehouse, day and driver, then select eligible waiting shipments for the route. Review stop order and addresses before starting. For a paper workflow, print the run sheet; for a phone workflow, the assigned driver opens their route. Start when the driver actually leaves. On return, reconcile successful and failed stops, returned packages and cash. Settle using the physical amount handed in after the required cashier payments, explaining any difference.

## If the next action is unavailable
Planning is not departure and starting is not successful delivery. An unpaid shipment blocked from going out is not made eligible by adding it to a route. A stop marked offline may still need confirmation. Settlement must not hide a failed stop or cash shortage; review the returned parcels as well as the financial total.

## On this screen
1. Day; 2. Driver Choose a driver Ana Pierre; 3. DEMO-0001.

[![Plan and settle home-delivery routes](/help/media/operations-v2/en-plan-deliveries.png)](/help/media/operations-v2/en-plan-deliveries.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
