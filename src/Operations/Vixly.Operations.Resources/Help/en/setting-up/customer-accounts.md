---
slug: customer-accounts
title: Suspend, reactivate, close or ban a customer
summary: When a customer breaks your terms or asks to leave: what each action does, who can do it, and what the customer is told.
section: setting-up
order: 109
permissions: [ops.customers.manage, ops.customer_terms.manage]
conditions: []
routes: [/staff/settings/terms, /staff/settings/terms/acceptances]
related: [plan-modules]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerStatusPanel.razor
  - src/Operations/Vixly.Operations.Domain/Customers/OperationsCustomer.cs
  - src/Operations/Vixly.Operations.Web/Components/Settings/CustomerTermsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/CustomerTermsAcceptancesPage.razor
  - src/Operations/Vixly.Operations.Domain/CustomerTerms/OperationsCustomerTermsDocument.cs
updated: 2026-11-25
review: ok
---

Open the customer from **Customers**. At the bottom of the page, choose the change and give a reason. The reason stays in the customer's history; the customer receives an email from {brandName} without it.

## The actions
- **Suspend**: the customer cannot sign in or send new shipments. Optionally choose **Reactivate automatically on (optional)**: the account becomes active again by itself that day. You can suspend again to change the day.
- **Reactivate**: ends a suspension, or reopens a closed account.
- **Close the account**: for a customer who leaves or asks to close. It can be reopened later.
- **Ban (breaks our terms, permanent)**: the account can never be reopened, and the customer's email and phone number cannot open a new account with your company.

Only the Owner and administrators can ban a customer or reopen a closed account. Those who manage customers can suspend, reactivate and close.

## Your terms and privacy notice
Write them under **Terms and privacy**. Choose **New version**, a version name and **Start from**: **The starting text** is a plain template filled with your company's details. It is a starting point, not legal advice: have your lawyer review it. Replace every point marked [[ … ]], write English at least, then **Publish**. Untick **Customers must accept this version** for a small change. Customers accept at sign-up, and new terms come first at their next sign-in; **Tell my active customers by email when it takes effect** also emails them. The **Acceptances** tab lists every customer who accepted: when, how, the IP address and the browser. Filter by **Version** (or **All versions**), search by customer, and choose **Export CSV** to download what is shown; each export is noted in the activity history. Click a version in the list to read the exact text the customer accepted. Customers accept on the portal only; their profile shows the version they accepted, with a link to read it. Once published, a version never changes, and your website shows it with a footer link. Only staff allowed to write the terms see this page: by default the Owner and administrators. It comes with the customer portal: a plan without the portal has no **Terms and privacy**.

## What happens to work in progress
Packages already received and shipments already paid keep moving, and can still be picked up. A customer who is not active cannot be billed on credit: they pay before their goods are released.

## Good to know
- The customer's page also lists their latest shipments, with where each one stands.
- Credit accounts are opened and changed from **Credit**, not from the customer's page.

## Worked example
When a customer must temporarily stop using the service, open that customer's status area and choose the appropriate offered action with a factual reason. Review what the customer will be told before confirming. To restore service, use the supported reactivation action and inspect the saved status, rather than registering the same person again.

## If the next action is unavailable
Suspension, closure and banning have different purposes and consequences. Do not pick the strongest action because it appears first. Existing shipments or account obligations remain real work; a status change is not a refund, debt settlement or physical disposal decision. Never use another customer's account to continue the same visit.

## On this screen
1. New status Close the account Ban (breaks our terms, permanent); 2. Reason; 3. Change the status.

[![Suspend, reactivate, close or ban a customer](/help/media/operations-v2/en-customer-accounts.png)](/help/media/operations-v2/en-customer-accounts.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
