---
slug: profit
title: Review profit per shipment
summary: The profit view compares shipment revenue and allocated costs for your company.
section: money
order: 110
permissions: [ops.costs.view]
conditions: []
routes: [/staff/profit]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Payables/ProfitPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Payables/GetOperationsProfit/GetOperationsProfitUseCase.cs
updated: 2026-11-11
review: ok
---

The profit view compares shipment revenue and allocated costs for {brandName}. Estimated carrier costs can change when actual bills arrive.

## Steps
1. Open **Profit per shipment** and choose the invoice period using **From** and **To**.
2. Choose **Show** to load the selected period.
3. Compare each shipment's revenue, carrier cost, other direct costs, profit and margin. Read any estimated-cost or not-dispatched indication.
4. Open the shipment number to investigate the underlying shipment rather than interpreting a total without its context.
5. Check the period totals and distinguish missing costs from confirmed zero costs. Revenue excludes sales tax and government duties or local taxes.
6. Choose **Download CSV** to export the same period when a working copy is needed. Verify the selected dates before using that export elsewhere.

## What happens next
This view reports calculated results; it does not correct a vendor bill or shipment charge. Correct underlying records through their normal workflows.

## Worked example
For the selected invoicing period, one shipment has revenue of 30, carrier cost of 12 and other direct cost of 3. Its profit is 15 before unrelated general overhead. Read any indication that the carrier cost is estimated or that the shipment has not yet departed. After an actual carrier bill is allocated, return to the same period and compare the changed cost and margin using the underlying shipment reference.

## If the next action is unavailable
A missing carrier rate is not evidence that transport costs nothing. Revenue excludes sales tax and government amounts collected on behalf of authorities. Choose matching date ranges when comparing exports; a report covering a different invoicing period is not a before-and-after comparison. Correct erroneous source bills or allocations rather than trying to type over a calculated profit.

## On this screen
1. From; 2. To; 3. Show.

[![Review profit per shipment](/help/media/operations-v2/en-profit.png)](/help/media/operations-v2/en-profit.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
