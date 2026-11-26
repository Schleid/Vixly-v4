---
slug: quotes
title: Give a customer a quote
summary: Price the route and packages, then save a quote for the correct customer.
section: at-the-counter
order: 30
permissions: [ops.quotes.create]
conditions: []
routes: [/staff/quotes]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Charges/QuotesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/QuoteInputForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsQuotesEndpoints.cs
updated: 2026-11-11
review: ok
---

A quote estimates the shipping work offered by {brandName}. It does not receive the goods, create a paid shipment or guarantee the final measured price. Use the actual destination and the best available package information, and explain the difference between an estimate and a completed shipment.

## Steps
1. Open **Quotes**. Enter the customer code when pricing for an identified customer; their own prices can then apply and the quote can be saved.
2. Choose origin, destination, delivery method and service. Compare all offered services only when you need that comparison.
3. Enter package weight, dimensions, declared value and contents using the displayed units and currency. Complete the relevant item type or extra choices. Rows without weight are left out.
4. Choose **Price it** and review the calculation for the intended service.
5. When offered for the selected customer, review the optional preferred total, its reason and the validity period, then choose **Save the quote**.

## What happens next
Check the saved quote and its validity. Use the available PDF or customer-email action only after checking the customer and content. Recalculate if route or package details change; do not treat an old quote as proof that the current boxes have been measured or paid for.

## Worked example
Price a box using its actual weight and dimensions, intended origin, destination, delivery mode and service. Identify Ana first when her customer-specific price should apply and the quote must be saved. Review chargeable weight, freight, extras, insurance and the total after calculation. Correct the quantity of a declaration-triggered extra when the actual goods require it. Save the quote for Ana only after confirming its route and items with her.

## If the next action is unavailable
A quote is not a received parcel, booked shipment or paid invoice. Missing route prices, a wrong destination or a customer-specific list can explain a surprising amount. Check the selected inputs and effective price date before promising a total. The final shipment can differ when actual boxes, declared goods or selected services differ.

## On this screen
1. From (drop-off) Any origin MIA · Miami receiving warehouse · Doral, US Port-au-Prince pickup point · Port-au-P; 2. To Port-au-Prince pickup point · Port-au-Prince, HT; 3. Service Every service offered.

[![Give a customer a quote](/help/media/operations-v2/en-quotes.png)](/help/media/operations-v2/en-quotes.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
