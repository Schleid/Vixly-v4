---
slug: report-rules
title: Understand the on-time report rules
summary: Report settings define what counts as late in the on-time report for your company.
section: reports
order: 30
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/reports]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportRulesPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: ok
---

Report settings define what counts as late in the on-time report for {brandName}. They are measurement rules, not an automatic change to a shipment promise.

## Steps
1. Open **Report settings** in the Settings part of the menu.
2. Read the departure-grace setting and compare it with how the business measures actual departure against planned time.
3. Review each **Service** and its days-to-ready target after arrival.
4. An empty target leaves that service unmeasured for that target; do not interpret it as a zero-day commitment.
5. Where editing is offered, change the grace hours and service targets to the agreed company definitions, then choose **Save**.
6. Run the on-time report again with the intended period and read its results in light of these definitions.

## What happens next
Changing a measurement rule can change how report results are interpreted. It does not record departure, clear customs, remove a hold or make a package ready for pickup.

## Worked example
Agree how many hours after planned departure count as late and how many days after arrival each service should take to become ready. Enter those definitions in the report settings and save through the offered edit action. Reopen the on-time report with the same period to interpret results against the saved rule. Leave a service target empty only when that service is intentionally not measured for that target.

## If the next action is unavailable
An empty target is not a promise of immediate readiness. Changing a reporting rule does not change a departure timestamp, clear customs or make a held parcel ready. If a reported delay looks wrong, investigate both the underlying event dates and the measurement rule before altering either.

## On this screen
1. A leg is late when it departs more than this many hours after its planned time; 2. Days after arrival; 3. Save.

[![Understand the on-time report rules](/help/media/operations-v2/en-report-rules.png)](/help/media/operations-v2/en-report-rules.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
