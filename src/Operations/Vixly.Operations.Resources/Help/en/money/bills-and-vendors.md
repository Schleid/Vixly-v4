---
slug: bills-and-vendors
title: Read and process bills from vendors
summary: Bills track what your company owes carriers, partner agents and other vendors.
section: money
order: 100
permissions: [ops.bills.enter, ops.bills.approve, ops.costs.view]
conditions: []
routes: [/staff/bills, /staff/bills/{billId:guid}, /staff/bills/new, /staff/vendors]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Payables/BillsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Payables/BillPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Payables/ListOperationsBills/ListOperationsBillsUseCase.cs
updated: 2026-11-11
review: ok
---

Bills track what {brandName} owes carriers, partner agents and other vendors. They are different from invoices sent to customers.

## Steps
1. Open **Bills** and review owed, overdue and waiting-for-approval totals. Filter by the required state.
2. Open a bill and compare vendor, their number, date, due date, amount and supporting information.
3. When entry is offered, choose **New bill**, select the vendor and category, enter dates and amounts, then **Save the bill**.
4. Allocate costs to the intended dispatch or shipment numbers where appropriate; unallocated amounts remain general costs.
5. When decision controls are offered, review another person's bill and choose **Approve** or **Send back (reason required)** with the required explanation.
6. Record an actual payment only through **Record a payment made** when offered, using its real date, method, amount and reference.

## What happens next
A saved bill may await approval. Recording a payment made does not itself send money to the vendor. Check the remaining balance afterward.

## Worked example
A carrier bills 120 for one dispatch. Select that carrier as the vendor, copy their bill number and dates, enter the amount and allocate the relevant cost to the dispatch number. A separate rent bill remains general overhead rather than being assigned to an unrelated shipment. After approval where required, record the payment that was actually made, with its date, method and reference; inspect the remaining owed amount.

## If the next action is unavailable
The same vendor's bill number twice may be a duplicate, not another expense. A person who entered a bill cannot act as the different approver where that separation is required. Recording payment does not transfer money to the vendor. An incorrect cost allocation can change shipment profit, so verify the referenced dispatch or shipment before saving.

## On this screen
1. From Ana Pierre; 2. For Freight Partner fee Customs Handling and delivery Supplies bought Rent Utilities Other; 3. Bill date.

[![Read and process bills from vendors](/help/media/operations-v2/en-bills-and-vendors.png)](/help/media/operations-v2/en-bills-and-vendors.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
