---
slug: extras-and-item-types
title: Extras and item types
summary: Extras add a charge when its selected circumstances apply to work for your company.
section: setting-up
order: 100
permissions: [ops.charges.configure]
conditions: []
routes: []
related: [price-lists, zones-and-routes]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Charges/ExtrasPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/ChargeExtraFields.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/ItemTypesPanel.razor
updated: 2026-10-25
review: ok
---

Extras add a charge when its selected circumstances apply to work for {brandName}. Item types describe goods with their own ocean prices. Check the transport tab before editing, and distinguish a charge’s name and matching rules from the amount that takes effect on a particular date.

## Steps
1. On the charges page, open **Add an extra charge** or expand an existing extra.
2. Enter **Name shown on the line**, **Amount or percentage** and the calculation choices.
3. Review **Applies**, matching words, service, country, route and delivery restrictions. Select the government-fee choice only for that kind of charge.
4. Set **Starts on** and save the extra.
5. For ocean goods, review **Ocean item types**. Enter the item name and matching words, then use **Add the item type** or **Save**.

## What happens next
Review the saved entry and any scheduled amount. Taking an extra or item type out of use keeps its record rather than deleting it. Creating an item type does not supply its price: review the matching ocean price list separately. Test a representative quote before relying on changed rules for customer work.

## Worked example
For a declaration-triggered extra, name the charge as customers should read it, choose its calculation and counting method, and set the applicable declaration words, service, delivery mode and destination. Review whether the charge is a government pass-through. For ocean item types, define a recognizable item and its declaration words, then set its price on the applicable ocean list.

## If the next action is unavailable
An extra that applies everywhere can affect unrelated quotes. A government pass-through is shown separately and is not discounted like ordinary company revenue. An ocean item's own-price method is different from air weight rating. Test matching and non-matching sample declarations before relying on a rule.

## On this screen
1. Add an extra charge; 2. Name shown on the line; 3. Government fee passed through (shown apart, never discounted).

[![Extras and item types](/help/media/operations-v2/en-extras-and-item-types.png)](/help/media/operations-v2/en-extras-and-item-types.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
