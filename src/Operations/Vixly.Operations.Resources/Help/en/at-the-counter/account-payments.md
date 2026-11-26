---
slug: account-payments
title: Receive a payment on a credit account
summary: A customer with a credit account pays any amount on the account: it pays the oldest charges first, and the customer gets a receipt.
section: at-the-counter
order: 50
permissions: [ops.payments.take]
conditions: []
routes: []
related: [credit-settings, payment-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/AccountPaymentDeskPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Cashier/AccountPaymentPage.razor
  - src/Operations/Vixly.Operations.Domain/Billing/OperationsAccountPayment.cs
updated: 2026-11-11
review: ok
---

A customer with a credit account at {brandName} does not pay each invoice. Invoices are charged to the account, and the customer pays the account: any amount, at any time, with one or more ways of paying. You never choose which invoices it pays.

## Steps
1. Open **Cashier** and find the customer. When the customer has a credit account, the page shows the account balance with **Receive a payment**. You can also start from the customer's credit account page.
2. Read the **Balance**, what is overdue and what is still available.
3. Type the amount, or use a button to fill in the whole balance or only what is overdue. Any amount up to the balance is accepted.
4. Choose how the customer pays: cash (give the amount handed over to see the change), cheque, Zelle, bank transfer or your company's own ways of paying. Add a line for each one if the customer pays in several ways.
5. If you take payments at more than one place, choose where under **Received at**. Cash goes into your open cash drawer there.
6. Choose **Receive the payment**. The receipt opens; **Print the receipt** gives the customer a copy.

## Where the money goes
The payment pays the interest first, if your company charges interest, then the charges with the oldest due date. The last one can be partly paid. The receipt lists each invoice it paid, what it put on it and what is left, with the balance before and after.

## Good to know
- An invoice charged to the account shows **Charged to account** and has no pay button of its own.
- Zelle and bank transfers wait in **Payments to verify** until someone else confirms the money arrived. Confirming one line of the payment confirms it on every invoice it paid.
- The customer receives the receipt by email, in their language.
- Customers can also pay their account themselves on the portal, by card, Zelle or bank transfer, as your company offers them there. Those payments appear in the same list, with their receipts.
- A payment above the balance is refused for now: take what is owed.
- Card payments on the account are not available at the cashier yet.
- The account page lists the latest payments; each opens its receipt. The monthly statement shows the payments received that month.
- Only people who take payments see **Receive a payment**.

## Worked example
If the account balance is 100 and Ana pays 30, enter an account payment of 30 and the matching tender lines. Inspect its receipt to see how the money was allocated; do not choose a particular shipment yourself. A pending transfer can affect several invoice allocations, so review the account receipt and confirmation state together.

## If the next action is unavailable
An invoice already charged to the account is not paid again through its individual invoice button. An amount over the account balance is refused. The account's card options on the customer portal are different from the methods currently offered at the staff account-payment desk.

## On this screen
1. Method Cash Bank transfer; 2. Amount; 3. Cash handed over.

[![Receive a payment on a credit account](/help/media/operations-v2/en-account-payments.png)](/help/media/operations-v2/en-account-payments.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
