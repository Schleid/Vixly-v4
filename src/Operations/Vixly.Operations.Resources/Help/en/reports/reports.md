---
slug: reports
title: Run and export a report
summary: Reports summarize work and results for your company.
section: reports
order: 10
permissions: [ops.reports.operations, ops.reports.finance]
conditions: []
routes: [/staff/reports, /staff/reports/{key}]
related: [scheduled-reports, report-rules, profit]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: ok
---

Reports summarize work and results for {brandName}. The reports and financial columns available depend on the work you can see.

## Steps
1. Open **Reports** and choose the report that answers your question.
2. Read the report description before comparing figures from different reports.
3. Select the displayed date range, period grouping, dimension, warehouse or days-back options that apply to that report.
4. Choose **Show** and review the applied filters, rows, totals and any previous-period comparison.
5. Read any truncated-result notice before treating the visible rows as a complete list.
6. Use the CSV, spreadsheet or PDF export offered on the report. Check that the exported file uses the intended filters before sharing it through the company process.

## What happens next
Reports read existing records; they do not correct them. Investigate an unexpected figure in its source workflow and distinguish operational counts from finance-only amounts.

## Worked example
To compare MIA and PAP activity for a month, choose an operational report, set that period and use the offered warehouse grouping. Apply filters, read column definitions and totals, then export the same filtered result. To investigate one count, return to the underlying operational records. Finance-only columns and reports can differ from an operational reader's view.

## If the next action is unavailable
A chart, a grouped total and an exported detailed list may summarize the same work differently. Read any truncation notice before treating visible rows as the whole dataset. Use matching dates and grouping for comparisons, and do not call a missing finance column zero revenue. A report does not correct its source records.

## On this screen
1. From; 2. To; 3. Rows Period Warehouse.

[![Run and export a report](/help/media/operations-v2/en-reports.png)](/help/media/operations-v2/en-reports.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
