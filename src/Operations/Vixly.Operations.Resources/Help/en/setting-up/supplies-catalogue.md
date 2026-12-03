---
slug: supplies-catalogue
title: Supplies catalogue and prices
summary: The supplies catalogue holds the goods and packing materials sold by your company.
section: setting-up
order: 210
permissions: [ops.charges.configure]
conditions: []
routes: [/staff/supplies, /staff/supplies/{supplyId:guid}]
related: [invoice-settings, price-lists]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SuppliesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyDetailsFields.razor
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyPriceFields.razor
updated: 2026-10-25
review: ok
---

The supplies catalogue holds the goods and packing materials sold by {brandName}. Review an existing entry before adding another, especially its code, barcodes and current price. Product details and dated prices are separate, so changing a name does not replace the price history.

## Steps
1. Open the supplies page and use **Code, name or barcode** or **Category** to find the item.
2. To add one, open **New supply**. Enter the code, category, unit and localized names; review tax and barcode choices.
3. Complete the initial price fields and select **Add the supply**.
4. To change an existing item, open its code, edit **Details and barcodes** and choose **Save**.
5. Under **A new price**, review the effective date, quantity breaks and warehouse prices. Select **Save the price** to save that price.

## What happens next
Check the saved item and its current or scheduled price. Future prices are not immediately current. Taking an item out of use is different from changing its price. Adding a catalogue entry or printing its labels does not receive physical stock or record a sale; those are separate tasks.

## Worked example
Create a recognizable item code and description for the packing material, choose its category and enter the price customers will be charged using the offered price fields. Review whether the item is active and whether stock counting is enabled for company supplies. Verify it can be found at the counter before staff start scanning its code during sales.

## If the next action is unavailable
Catalogue price, warehouse stock and supplier purchase cost are different records. Creating an item does not receive physical stock. A renamed supply code should still match the labels staff scan; a barcode not found at the counter is not a reason to sell an unrelated item.

## On this screen
1. Item code; 2. Category; 3. Name (English).

[![Supplies catalogue and prices](/help/media/operations-v2/en-supplies-catalogue.png)](/help/media/operations-v2/en-supplies-catalogue.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
