---
slug: plan-shipments
title: Your plan's shipments each month
summary: Some plans include a number of shipments a month. See where you stand, what extra shipments cost, and when new shipments stop.
section: setting-up
order: 106
permissions: [ops.settings.edit]
conditions: []
routes: []
related: [company-settings]
sources:
  - src/Operations/Vixly.Operations.Application/Plans/OperationsShipmentCap.cs
  - src/Operations/Vixly.Operations.Web/Components/SignIn/WorkspacePage.razor
updated: 2026-11-19
review: ok
---

Some plans include a number of shipments each calendar month, counted in {brandName}'s time zone. Every shipment counts: those created at the counter, by customers in the portal, and for packages that arrive at your warehouse. Cancelled shipments do not count.

## What happens through the month
1. *At 80%* of your plan's shipments, the workspace shows a notice and the Owner gets an email.
2. *Above 100%*, work goes on. Each extra shipment is charged at your plan's price per extra shipment, on your next invoice.
3. *At 125%*, a last warning: new shipments stop at 150% unless you change your plan.
4. *Above 150%*, new shipments at the counter and in the portal stop until you change your plan or the month ends. Receiving, payments, dispatch and releases keep working, and packages that arrive still get their shipment.

## The grace month
The first time your company goes above 150%, new shipments are not stopped that month. Extra shipments are still charged. This happens only once.

## Good to know
- Only the people who manage the company's settings see the notice in the workspace.
- Customers who try to request a shipment in the portal while new shipments are stopped are asked to contact you; they are not told about your plan.
- A new month starts the count again.
- Your plan is shown on **Billing, plan and licences**. To raise your limit, change to a larger plan there.

## Worked example
Review the current month's shipment use and the plan information before a busy receiving period. If the included amount is nearly used, review the displayed extra-shipment or plan option with the owner. Count work across the company's supported entry paths rather than assuming counter shipments and portal shipments have separate allowances.

## If the next action is unavailable
Deleting or recreating a workflow is not a way to avoid a plan limit. A cancelled shipment and a completed shipment have different counting treatment. Follow the actual billing or plan action offered; a role change does not purchase extra capacity or settle overdue subscription charges.

## On this screen
1. Pay online.

[![Your plan's shipments each month](/help/media/operations-v2/en-plan-shipments.png)](/help/media/operations-v2/en-plan-shipments.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
