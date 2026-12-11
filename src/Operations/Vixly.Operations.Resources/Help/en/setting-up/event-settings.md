---
slug: event-settings
title: Event causes and notifications
summary: Event settings give your company a consistent set of reasons for delays and exceptions, together with notification choices.
section: setting-up
order: 180
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/events]
related: [company-settings, pickup-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Events/EventSettingsPage.razor
updated: 2026-12-02
review: ok
---

Event settings give {brandName} a consistent set of reasons for delays and exceptions, together with notification choices. Review the customer-facing wording before changing a cause. Configuring a reason makes it available for later work; it does not record that an event happened to any shipment.

## Steps
1. Open **Events settings** and review the existing notification choices.
2. Check **Email customers about delays and exceptions (one email per shipment)** and **Email customers when a shipment is ready for pickup** where editing is available. When your plan includes door pickup, the **Door pickup emails** group has one switch for each email: on the way, picked up, missed and received.
3. Review the standard causes listed for each kind of event. Keep the causes your company intends staff to use selected.
4. Under **The company’s own causes**, review existing custom causes and their active status.
5. If **Add a cause** is available, select the event kind, complete the localized wording fields and add the cause. Use **Save** for changes to an existing form.

## What happens next
Reopen the page and check the saved causes and notification choices. Review all language fields so customers receive meaningful wording. A cause can be taken out of use without recording a new operational event. Staff must still select the appropriate reason when recording a real delay or exception.

## Worked example
Configure causes that explain real exceptions staff encounter, using clear wording for their intended audience. Separately review which event emails the company sends, including the ready-for-pickup notice where offered. Save and inspect how staff choose a cause and how the resulting customer-facing event is presented.

## If the next action is unavailable
A notification setting does not record the underlying event. A ready email is not a release receipt. Internal operational details should remain in their intended internal fields; do not use a cause name to expose private staff notes or to promise a delivery that did not occur.

## On this screen
1. Email customers about delays and exceptions (one email per shipment); 2. Email customers when a shipment is ready for pickup; 3. Bad weather.

[![Event causes and notifications](/help/media/operations-v2/en-event-settings.png)](/help/media/operations-v2/en-event-settings.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
