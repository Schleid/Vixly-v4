---
slug: subscriptions
title: Change a company’s plan and licence quantity
summary: Preview subscription changes, check when they apply and explain company payment and renewal rules.
section: commercial
order: 20
permissions: [platform.subscriptions.view, platform.subscriptions.manage]
conditions: []
routes: [/subscriptions]
related: [company-page, licences-and-devices]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscription.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionForm.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantLimits.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionActions.razor
  - src/Platform/Vixly.Platform.Domain/Subscriptions/PlatformSubscription.cs
  - src/Platform/Vixly.Platform.Application/Messaging/PlatformSubscriptionBillingHandler.cs
updated: 2026-12-10
review: ok
---

Use **Subscription** on the company's page to review or change its Vixly plan. Verify the company, current term, renewal date, licences bought and devices occupying licences before making a change.

## Preview a staff change
1. Choose **Change plan, term or licences** where offered.
2. Select **Plan**, **Term** and the total **Licences** required, rather than the number to add.
3. Choose **Preview**. Check the charge now, next-period amount and effective date. A quote is not a completed change.
4. Choose **Confirm** only after reviewing the result and complete any identity confirmation. Recheck the saved subscription.

An eligible upgrade or licence increase performed by Control applies through the staff workflow immediately. A decrease or term change is scheduled for renewal. Read the actual preview rather than promising a date from the plan name. Use **Cancel scheduled change** if the company should keep its existing arrangement instead.

## Changes requested in Operations
Company owners and administrators preview their own changes under Billing, plan and licences. An increase charged now waits for its invoice to be paid before the new capacity becomes usable. If unpaid by its due date, that change is cancelled. Another change cannot be requested while it awaits payment. Do not confuse this company flow with the staff change above.

## Reductions and limits
A scheduled reduction can be requested even while too many devices occupy licences. Those devices must actually be released before renewal; pending requests still count. If the target is not met, the reduction is cancelled, the current plan remains and the Owner is emailed.

If usage exceeds the licence limit in force, new licences and devices are restricted. At renewal, unused licences above the limit are dropped, while occupied licences remain billable. For example, with eight bought, six occupied and a limit of five, the renewed quantity is six. Check authorized company-specific limits before advising a customer; Operations displays the effective limit without its internal origin.

## A newer version of the plan
A company keeps the version of its plan it renewed on until its next renewal, even after a newer version is published. When the newer version only adds modules or raises limits, a staff member with the right to manage subscriptions can give it now: choose **Give the newest version now**, type the reason and confirm your identity. The company gets the newer modules and limits at once (Operations sees them within 5 minutes); its price stays the same until renewal. No invoice and no email are sent; the subscription history records it. When the newer version removes a module or lowers a limit the company has, the action is not offered and the change waits for renewal.

## Trials
A company's first invoice is issued when its trial starts and is due on the trial's last day. Nothing is charged before then, and the company keeps full use of Operations until the invoice is due. Extending the trial moves the due date; ending it early makes the invoice due at once. A change made here during the trial keeps the trial and issues the invoice again for the new amount. Cancelling during the trial voids the invoice. If the company pays early, its paid period still starts when the trial ends. If it adds licences itself during the trial, it pays for them at once, and the trial ends when that invoice is paid.
