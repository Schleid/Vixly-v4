---
slug: cancel-or-stop-charging
title: Cancel your subscription or stop automatic charging
summary: Cancel at the end of the period, keep your subscription, turn off automatic charging or remove a saved card.
section: team-and-company
order: 71
permissions: []
conditions: [owner_or_admin]
routes: []
related: [billing-plan-and-licences, subscription-invoices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/SubscriptionControls.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsPlanEndpoints.cs
updated: 2026-12-03
review: ok
---

Open **Company**, then **Billing, plan and licences**. The part **Cancelling and payment** lets {brandName}'s Owner end the subscription or change how invoices are paid, without writing to anyone. Administrators see the same part, read only. Every action asks for the Owner's authenticator code (or password, when the company does not require one).

## Cancel at the end of the period
1. Open **Cancel at the end of the period** and read what happens: the subscription stays active until the date shown, then ends, and nothing more is charged after that date.
2. Say why you are leaving if you wish; it is optional.
3. Enter your code and select **Cancel at the end of the period**.

Until that date everything keeps working. If you change your mind, select **Keep my subscription** with your code, and it renews as before.

During a trial the button reads **Cancel the trial now**: the trial ends at once and nothing is charged. Your workspace closes then, so export what you need first.

Your data stays available as the terms describe: after the account ends you may ask for an export within 30 days.

## Automatic charging
**Automatic charging** says whether the saved card is charged when an invoice is due, and since when you agreed to it.
- To stop it, enter your code and select **Turn off automatic charging**. Each invoice is then paid with **Pay online**.
- To turn it back on, pay an invoice online and agree to automatic charging on the payment page.

## Saved cards
**Saved cards** lists each card with its brand, last four digits and expiry; the card charged first is marked. To remove one, enter your code and select **Remove** next to it. If automatic charging is on and no card is left, the next invoice waits for **Pay online**.

## Good to know
- Card numbers are never stored by {brandName}: the payment provider keeps them.
- Refunds follow your terms of service.
- A change of plan scheduled for the renewal is cancelled by the same renewal if the subscription ends.
