---
slug: supply-discounts
title: Approve a supplies discount
summary: An above-limit supplies discount needs a separate approver at your company.
section: money
order: 90
permissions: [ops.discounts.approve]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterSuppliesPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCounterSupplyEndpoints.cs
updated: 2026-11-11
review: ok
---

An above-limit supplies discount needs a separate approver at {brandName}. Review the proposed sale while the clerk is serving the customer.

## Steps
1. Ask the clerk to show the intended shipment or supply order and affected supply line.
2. Check item, quantity, unit price and proposed **Discount**. Review **Reason** and the resulting total.
3. Expand **Approval** when offered for the above-limit change.
4. The approving person enters their own **Approver’s email** and **Their code or password** privately. Never ask another person to send you their code or password.
5. Save the line with **Save** and read the result. A refused approval does not apply the requested discount.
6. Check the line amount and **Supplies total** before the clerk confirms the order or shipment.

## What happens next
Approval applies to the proposed change. It does not confirm the whole sale, issue a payment or authorize unrelated discounts.

## Worked example
The clerk proposes a discount on two packing boxes. Check the specific line's quantity, unit price, percentage and reason, plus the resulting supplies total. An above-limit change requires the approving person to enter their own approval details on that line. After saving, read the actual new line amount. Approval should refer to the proposed discount, not to an unrelated previous line or another customer's order.

## If the next action is unavailable
Do not ask a colleague to dictate or send an authenticator code or password. The approving person enters it privately. A failed approval does not apply the requested discount, and an approved discount does not finalize or pay the sale. Review all supplies before the final counter parcel closes the shipment.

## On this screen
1. Quantity; 2. Discount; 3. Reason.

[![Approve a supplies discount](/help/media/operations-v2/en-supply-discounts.png)](/help/media/operations-v2/en-supply-discounts.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
