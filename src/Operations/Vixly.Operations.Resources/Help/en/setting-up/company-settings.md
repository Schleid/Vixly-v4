---
slug: company-settings
title: Company settings
summary: Use company settings to review how your company records money, measurements and daily work.
section: setting-up
order: 20
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings]
related: [invoice-settings, payment-settings, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/SettingsPage.razor
updated: 2026-11-04
review: ok
---

Use company settings to review how {brandName} records money, measurements and daily work. These choices affect more than one screen, so check the current values before changing them. Some readers can review settings without changing them; follow the editable controls and save button shown on your page.

## Steps
1. In the Settings part of the menu, open **General settings**.
2. Review **Billing currency**. Read the notice beside it: once invoices exist, the currency is locked.
3. Check **Weight**, **Dimensions** and **Time zone** against the way your company works.
4. Review the collection, credit, public pricing and delivery choices. Read the sign-in requirements before changing them.
5. Review the document prefixes under **Numbering**. If the page allows editing, choose **Save**.

## What happens next
Read the result and reopen the page to confirm the recorded choices. A saved setting does not itself create an invoice, receive a package or configure a payment provider. Use the dedicated invoice and payment settings pages for their detailed rules.

## Worked example
Set the billing currency before issuing the first invoice: once invoices exist, that currency cannot be changed here. Choose the weight and dimension units staff actually use at the scales, and the time zone used for business dates. Review pickup versus home delivery, customer credit and freight collect as separate choices, then save and reopen the page to verify them.

## If the next action is unavailable
Changing displayed measurement units does not mean a box was remeasured. Freight collect permits travel before payment; it does not mean free shipping. If the currency field is locked, do not create a second invoice or change a prefix to try to unlock it.

## On this screen
1. Billing currency AED AFN ALL AMD ANG AOA ARS AUD AWG AZN BAM BBD BDT BGN BHD BIF BMD BND BOB BRL BSD BTN BWP B; 2. Weight Kilograms (kg) Pounds (lb); 3. Time zone.

[![Company settings](/help/media/operations-v2/en-company-settings.png)](/help/media/operations-v2/en-company-settings.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
