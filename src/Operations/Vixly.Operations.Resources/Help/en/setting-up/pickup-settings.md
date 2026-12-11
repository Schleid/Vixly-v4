---
slug: pickup-settings
title: Pickup settings
summary: Pickup settings define how your company records handover at the destination counter and handles pickup-related charges.
section: setting-up
order: 190
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/pickup]
related: [delivery-settings, event-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupSettingsPage.razor
updated: 2026-12-03
review: ok
---

Pickup settings define how {brandName} records handover at the destination counter and handles pickup-related charges. Review the company’s proof requirements before changing the form. The settings describe the company’s working rules; they do not hand over a package or confirm a customer’s identity on their own.

## Steps
1. Open **Pickup settings** and review **Proof asked at the counter**. Read the explanatory hint before selecting proof choices where editing is available.
2. Review **Bill destination charges (duties, local taxes and fees)** and the explanation beside that choice.
3. Under **Storage at the destination**, check whether destination storage charging is enabled.
4. Review **Free days** and the storage amount shown on the form. Use the company’s displayed currency rather than assuming a fixed amount.
5. Under **Reminders for waiting packages**, set **Reminder days**: four days, separated by commas (for example 7, 14, 21, 25). The fourth reminder is the final notice to the customer.
6. Choose **Save** if available and read the result.

## What happens next
Reopen the page and check the saved rules before using them at the counter. Free days and storage charges are separate from the proof collected during handover. Changing this configuration does not itself release a shipment, collect an outstanding balance or create proof that a customer received their goods.

## Worked example
Choose which proof the pickup counter must collect: identity, signature, pickup code or photo as offered. Review destination billing and storage rules, including whether destination storage is enabled, its free period and per-parcel daily fee. Save, then inspect a ready shipment's pickup form to confirm the required proof and billing behavior match the chosen company policy.

## If the next action is unavailable
Proof requirements apply to the person actually collecting. A storage fee setting is not a payment and does not release a parcel. Turning a proof on should be accompanied by a usable counter device and a clear staff procedure; do not ask staff to invent a signature or bypass a missing code.

## On this screen
1. An ID (its last 4 characters are kept); 2. A signature on screen; 3. A pickup code sent to the customer.

[![Pickup settings](/help/media/operations-v2/en-pickup-settings.png)](/help/media/operations-v2/en-pickup-settings.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
