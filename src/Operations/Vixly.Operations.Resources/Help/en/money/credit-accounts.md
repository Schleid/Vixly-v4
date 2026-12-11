---
slug: credit-accounts
title: Manage customer credit accounts
summary: Credit accounts track approved customer borrowing from your company.
section: money
order: 70
permissions: [ops.customers.credit]
conditions: []
routes: [/staff/credit, /staff/credit/customers/{customerId:guid}, /staff/credit/charges]
related: [credit-settings, credit-contract, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditAccountsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditAccountPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditChargesPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Credit/GetOperationsCreditAccount/GetOperationsCreditAccountUseCase.cs
updated: 2026-11-11
review: ok
---

Credit accounts track approved customer borrowing from {brandName}. Opening an account does not mean every future charge will be accepted.

## Steps
1. Open **Credit accounts** and find the customer account. Check owed, available and overdue amounts.
2. For a new account, verify **Customer code**, enter the displayed limit and **Terms (days)**, then use **Open the account**.
3. Open an existing account to review its position, invoices, contract status and account state.
4. When changing the limit, terms or state, enter the required reason and choose **Save**. Review the resulting account before allowing further work.
5. Use **Statement (PDF)** when the account offers it. Handle waiting above-limit charges through the decision list shown on the credit page.
6. Direct payments on charged invoices to the account-payment workflow; do not treat another invoice payment as an account settlement.

## What happens next
Company credit settings, account state, contract requirements and limits still govern billing. A marked customer without an account cannot be billed on that mark alone.

## Worked example
Before opening Ana's account, confirm her customer code and the approved limit and payment terms. Review whether the current credit contract has been signed through the customer portal before expecting invoices to be charged. After a charge, inspect owed, available and overdue amounts, not only the original limit. If an above-limit charge awaits a decision, review that specific invoice and the account position before approving or refusing it.

## If the next action is unavailable
An active account can still be unable to accept a charge because company credit is off, a contract is unsigned, the limit is reached or another account condition applies. A customer marked for credit without an actual account is not ready to bill. Paying a charged invoice uses the account-payment desk; changing the credit limit does not settle the customer's debt.

## On this screen
1. Limit (USD); 2. Terms (days); 3. State Active On hold Closed.

[![Manage customer credit accounts](/help/media/operations-v2/en-credit-accounts.png)](/help/media/operations-v2/en-credit-accounts.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
