---
slug: scheduled-reports
title: Schedule a report by email
summary: A report schedule sends recurring exports to selected staff at your company.
section: reports
order: 20
permissions: [ops.reports.operations, ops.reports.finance]
conditions: []
routes: []
related: [reports]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportScheduleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportSchedulesPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: ok
---

A report schedule sends recurring exports to selected staff at {brandName}. Review recipients and filters before scheduling repeated email.

## Steps
1. Run the intended report and set the filters you want future exports to use.
2. Expand **Email this report regularly** on the report page.
3. Choose **How often** and **File**. The period is the day, week or month just past, not a permanently frozen historical date range.
4. Under **Send to**, select the intended staff. Check each recipient rather than relying on a similar name.
5. Choose **Schedule** and review the schedule in the report list.
6. Check next-run and last-sent information. Use **Stop** when recurring email is no longer wanted rather than creating another schedule to cancel it.

## What happens next
Each recipient receives only what their own current access allows. A saved schedule does not prove the first email was already delivered.

## Worked example
After running the intended warehouse report with the correct filters, expand its scheduling form. Choose daily, weekly or monthly frequency, file format and the specific staff recipients. Save, then inspect the next run and last sent information in the schedules list. The scheduled period moves with the day, week or month just completed; it is not the old fixed date range forever.

## If the next action is unavailable
Each recipient receives data according to their own current access. Do not add an unrelated person to make a restricted report arrive. An existing schedule may already send the same report, so inspect it before creating another. Stop an unwanted schedule through its offered stop action; scheduling a second copy does not replace the first.

## On this screen
1. How often Every morning (yesterday) Every Monday (last week) On the 1st (last month); 2. File CSV Excel; 3. Ana Pierre.

[![Schedule a report by email](/help/media/operations-v2/en-scheduled-reports.png)](/help/media/operations-v2/en-scheduled-reports.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
