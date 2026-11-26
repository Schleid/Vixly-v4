---
slug: billing-plan-and-licences
title: Your plan and licences
summary: See your plan and the devices holding a licence, buy licences, change plan, and free or block a device.
section: setting-up
order: 104
permissions: []
conditions: [owner_or_admin]
routes: [/staff/billing]
related: [licences-and-devices, plan-shipments, plan-modules]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/PlanPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/PlanChangeForms.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/DeviceDetailPage.razor
updated: 2026-11-19
review: ok
---

Open **Company**, then **Billing, plan and licences**. Only the Owner and Administrators see this tab. Every change asks for your authenticator code (or your password, if {brandName} does not require one).

## Your plan
The top of the tab shows your plan, its term, when it renews, its price per licence, the licences in use and how many your plan allows.

## Buy licences
1. Under **Buy licences**, enter the total number of licences you want. You cannot go above what your plan allows; for more, change to a larger plan.
2. Select **See the price**. You see what is charged now for the rest of the period.
3. Enter your code and select **Confirm the change**.
4. Pay the invoice with **Pay now**. The new licences can be used as soon as the invoice is paid. Unpaid by its due date, the change is cancelled.

## Change plan
1. Under **Change plan**, each plan has its own card. Yours is marked **Current plan**; the cheaper plans before it are marked **Downgrade** and the dearer ones after it **Upgrade**. On the card you want, choose the term and the number of licences, then select the card's button to see the price.
2. Check what you see before you confirm:
   - *A larger plan or more licences* is charged now and applies once its invoice is paid, as above.
   - *A smaller plan, fewer licences or another term* applies at your renewal. Nothing is charged now.
3. Enter your code and select **Confirm the change**.

A change scheduled for your renewal shows at the top with its date. To keep your plan as it is, select **Cancel the scheduled change**.

## Fewer licences
If more devices hold a licence than the number you are moving to, request the release of the extra devices before your renewal. If they still hold a licence at the renewal, the change is cancelled, you keep your plan, and the Owner gets an email.

## Free a licence or block a device
A licence is freed only after a review: you ask, and the answer comes by email.
1. In **Licences**, open the device.
2. To free its licence, choose the reason and select **Request release**. The device keeps working and keeps its licence until the request is approved. While it waits, **Withdraw the request** takes it back.
3. If the device is lost or stolen, select **Block**. Nobody can sign in from it from that moment. Its licence stays taken until the release is approved.

## Good to know
- If more devices hold a licence than your plan allows, the tab says so. Until you are back within the limit, no licences can be bought and no new device can be added. At your renewal, the licences still in use above the limit are billed with it.
- Invoices and billing documents are further down the same tab.

## Example
You have five licences and need two more. Enter seven as the total, not two. Check the preview and pay the resulting change invoice; previewing or confirming alone does not activate paid extra capacity.
