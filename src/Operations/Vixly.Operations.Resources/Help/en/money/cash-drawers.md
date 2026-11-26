---
slug: cash-drawers
title: Open and close your cash drawer
summary: A cash drawer records the cash you handle at a warehouse for your company.
section: money
order: 20
permissions: [ops.payments.take]
conditions: []
routes: [/staff/cashier/drawers, /staff/cashier/drawers/{drawerId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashDrawersPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashDrawerPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/CloseOperationsCashDrawer/CloseOperationsCashDrawerUseCase.cs
updated: 2026-11-11
review: ok
---

A cash drawer records the cash you handle at a warehouse for {brandName}. Count actual money at opening and closing.

## Steps
1. Open **Cash drawers** from the cashier.
2. Under **Open my cash drawer**, choose **Warehouse** and enter **Starting float**, then choose **Open**.
3. Use your own open drawer for cash payments and refunds at that warehouse.
4. Open the drawer record and compare **Cash in**, **Cash out (refunds)** and **Expected cash** with the recorded transactions.
5. At the end, count the physical cash and enter **Counted**. Explain a mismatch in **Note (required when it does not match)**.
6. Choose **Close** and review **Difference**. Do not change the count merely to make it match.

## What happens next
Closing records the counted amount and difference. A closed drawer is not an open drawer for the next cash transaction.

## Worked example
You open with a real float of 20, receive 30 in recorded cash payments and make a recorded cash refund of 5. Expected cash is then 45. At closing, count the physical notes and coins independently. If you count 43, enter 43 and explain the shortage of 2; do not type 45 to make the report balance. Review the closed drawer's cash-in, cash-out, counted amount and difference together.

## If the next action is unavailable
A drawer belongs to the cashier and warehouse shown. Viewing another person's drawer does not make it yours to close. Transfer and card payments are not cash in the drawer. A refund taken from the wrong physical drawer creates a real mismatch even if the invoice is correct. Keep a shortage explanation factual so finance can investigate it.

## On this screen
1. Counted; 2. Note (required when it does not match); 3. Close.

[![Open and close your cash drawer](/help/media/operations-v2/en-cash-drawers.png)](/help/media/operations-v2/en-cash-drawers.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
