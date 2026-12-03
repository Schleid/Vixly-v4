---
slug: employee-discounts
title: Employee discounts
summary: Employees get a discount on their own shipments, within a monthly cap, given by an administrator.
section: setting-up
order: 165
permissions: [ops.employee_discounts.manage]
conditions: []
routes: [/staff/settings/employee-discounts]
related: [credit-settings, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/EmployeeDiscountsPage.razor
  - src/Operations/Vixly.Operations.Application/EmployeeDiscounts/OperationsEmployeeDiscounting.cs
updated: 2026-11-05
review: ok
---

Employee discounts let {brandName} give its employees a discount on the shipments they send for themselves. The discount is on the freight and the company's own fees, never on taxes, insurance, destination charges or supplies, and it stops at a monthly cap. Only the employee's own customer account, as sender, gets it.

## Steps
1. Open **Employee discounts** and tick **Employee discounts are on**, then choose **Save**.
2. Under **Levels**, add a level: a **Name**, a **Percent** and a monthly cap, then choose **Add a level**. Make as many levels as you need, such as one for staff and one for managers.
3. Ask the employee for the code of their own customer account. Under **Employees**, choose the employee, enter **Their customer code**, choose the **Level** and choose **Give the level**.
4. To stop a discount, choose **Take back** beside the employee. To end a level for everyone, choose **Retire** beside it.

## What happens next
From the next invoice, the employee's shipments show the discount on the invoice and its PDF. Once the month's cap is used, the rest is at the normal price until the next month. A colleague serves the employee at the counter and takes their payment: nobody serves their own account, and nobody gives or changes their own level. A suspended or removed employee gets no discount. A customer card or a special price for the account stands instead of the discount. The **Employee discounts** report lists, per employee and month, the invoices with a discount, the discount given and the cap.

## Worked example
Create an employee-discount level with its percentage and monthly cap, then assign the appropriate employee and their own customer account. Inspect remaining cap use when pricing the employee's shipment. The discount belongs to that employee's eligible own work; it is not a general customer price list to reuse for friends or unrelated accounts.

## If the next action is unavailable
Nobody assigns their own level. A monthly cap can limit a percentage that otherwise looks valid. An employee discount does not erase government charges or establish payment. If the employee's own account is wrong, correct the assignment rather than applying the benefit to another customer.

## On this screen
1. Employee discounts are on; 2. Save; 3. Name.

[![Employee discounts](/help/media/operations-v2/en-employee-discounts.png)](/help/media/operations-v2/en-employee-discounts.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
