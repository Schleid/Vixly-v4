---
slug: supplies-stock
title: Receive, move and count supplies stock
summary: Supplies stock tracks packaging materials for your company.
section: money
order: 80
permissions: [ops.supplies.stock]
conditions: []
routes: [/staff/supplies/stock]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyStockPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyStockForms.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsSupplyStockEndpoints.cs
updated: 2026-11-11
review: ok
---

Supplies stock tracks packaging materials for {brandName}. It is separate from customers' parcels and their undeclared-package counts.

## Steps
1. Open **Supplies stock** and select the intended warehouse.
2. For a delivery, use **Receive supplies**, select **Supply** and enter the actual quantity and supporting reference before **Add to the stock**.
3. For a correction, use **Adjust the stock**, enter positive or negative **More or fewer**, the reason and note, then **Adjust**.
4. For a warehouse transfer, choose the destination and quantity under **Send to another warehouse**. Use **Send** only for the materials actually sent.
5. The destination confirms arriving transfers using **Received here**. In transit is separate from stock already on hand.
6. Use **Start a count** for a physical supplies count. Check counted lines before closing; closing corrects those supplies' stock.

## What happens next
Review on-hand and in-transit quantities. Investigate low stock and unexpected differences before making another adjustment.

## Worked example
Ten packing boxes arrive at MIA: use the receipt form for ten of the correct supply, keeping the supplier or delivery-note reference. Sending four to another warehouse creates an in-transit transfer; the destination records receipt when the four physically arrive. If a shelf count finds only five when six are recorded, investigate and use the stock correction or count workflow with its reason, rather than recording a fictitious receipt or transfer.

## If the next action is unavailable
Supplies stock is packaging inventory, not customers' parcels. A negative adjustment removes stock; check the sign and warehouse before saving. Closing a supplies count corrects the counted supply lines, so enter actual quantities independently of the displayed expected stock. In-transit stock is not already available at the destination.

## On this screen
1. On hand; 2. Receive supplies; 3. Adjust the stock.

[![Receive, move and count supplies stock](/help/media/operations-v2/en-supplies-stock.png)](/help/media/operations-v2/en-supplies-stock.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
