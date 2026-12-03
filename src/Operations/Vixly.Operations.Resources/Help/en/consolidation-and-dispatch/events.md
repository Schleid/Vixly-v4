---
slug: events
title: Read and record shipment events
summary: Events explain what happened to a package, shipment or dispatch at your company.
section: consolidation-and-dispatch
order: 60
permissions: [ops.events.view, ops.events.add]
conditions: []
routes: [/staff/events, /staff/events/{kind}/{id:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Events/EventsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Events/EventTimelinePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsEventEndpoints.cs
updated: 2026-11-11
review: ok
---

Events explain what happened to a package, shipment or dispatch at {brandName}. Review the timeline before adding information that may already exist.

## Steps
1. Open the events page and find the intended object by its number.
2. Open its timeline and check the object type, number, dates and warehouse.
3. Use the available filters and paging to distinguish older entries from events that have not happened.
4. When the event form is offered, choose the actual event and cause, and enter the occurrence time, place and supporting note requested.
5. Review customer-visible information separately from internal notes before submitting the offered event action.
6. Read the resulting timeline. Do not record departure, delivery or an exception merely to make tracking look complete.

## What happens next
Event visibility and notices follow the event and company settings. A note is not a substitute for the actual receiving, dispatch or proof-of-delivery workflow.

## Worked example
To investigate a delayed shipment, open its exact number and read the timeline in order, including internal and customer-visible entries as offered. If an actual exception needs recording, choose the supported event and cause, occurrence time and place, then write a factual explanation suitable for the intended audience. Review the resulting entry before communicating the updated tracking position.

## If the next action is unavailable
A tracking note must not invent an arrival or departure. Use the actual receiving, transport or delivery workflow to establish those movements. An event on a dispatch can affect several parcels, so confirm the object type as well as its number. Internal carrier or bundle information is not automatically customer-facing.

## On this screen
1. Note (staff only); 2. Cause (delay or exception) — choose for a delay or an exception —; 3. Line for the customer (optional).

[![Read and record shipment events](/help/media/operations-v2/en-events.png)](/help/media/operations-v2/en-events.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
