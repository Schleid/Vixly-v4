---
slug: credit-settings
title: Credit account settings
summary: Credit settings define the company-wide choices used when your company offers account credit.
section: setting-up
order: 160
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/credit]
related: [company-settings, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/SettingsPage.razor
updated: 2026-11-11
review: ok
---

Credit settings define the company-wide choices used when {brandName} offers account credit. They are different from an individual customer’s credit limit or unpaid balance. Review the existing choices before changing them, especially the payment terms and what happens when a customer would exceed a limit.

## Steps
1. Open **Credit settings** from the navigation.
2. Read any notice that credit is off. The company’s general credit choice is reviewed in company settings.
3. Review **Terms (days)** for the default payment period.
4. Under **When a charge goes above the limit**, read each available rule and select the intended one when editing is allowed.
5. Review **Tell customers each month that their statement is ready**.
6. Under **Interest on overdue amounts**, tick **Charge interest on overdue amounts** only if your company charges interest, then type the **Monthly rate (%)** and, if you want one, a minimum interest charge. Choose **Save** if the form provides that button, then read the result.

## Interest
Interest is counted day by day on what is overdue, with no grace period, and charged on the 1st for the month before as its own invoice on the account. Only customers who signed account terms showing a rate pay interest: changing the rate here applies to terms signed from now on, never to a signed account. Check the rates allowed where you operate.

## What happens next
Reopen the page to confirm the stored choices. Saving these rules does not give every customer a credit account or change a particular customer’s limit. Review customer-specific credit separately. Readers with a read-only form can inspect the rules without changing them; the lack of a save button does not mean their review failed.

## Worked example
Choose the company's default payment terms and what should happen when a charge would exceed an account's limit. Review statement and interest options only where the company uses them, then save. Test how an active signed account and a waiting or over-limit account are presented before telling staff that all account customers can ship on credit.

## If the next action is unavailable
Company-wide credit settings do not open or sign an individual account. Changing default terms is different from changing a customer's signed account terms. A waiting above-limit decision is not an approved charge, and an overdue amount is not settled by raising a limit.

## On this screen
1. Terms (days); 2. Refuse it; 3. Monthly rate (%).

[![Credit account settings](/help/media/operations-v2/en-credit-settings.png)](/help/media/operations-v2/en-credit-settings.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
