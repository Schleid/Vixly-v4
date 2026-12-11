---
slug: credit-contract
title: The credit contract and signatures
summary: Upload your credit contract as a PDF; each customer signs it on the portal before anything is charged.
section: setting-up
order: 161
permissions: [ops.customers.credit]
conditions: []
routes: []
related: [credit-settings, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditContractPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditSignaturePanel.razor
  - src/Operations/Vixly.Operations.Domain/Billing/OperationsCreditContract.cs
updated: 2026-11-11
review: ok
---

{brandName} opens a credit account only with a contract the customer has signed. You upload your own contract; the customer signs it on the portal, usually on a phone, together with a one-page sheet of their own account terms (credit limit, payment terms, and later the interest rate).

## Upload your contract
1. Open **Credit**, then **Credit contract**.
2. Download a sample in Word if you need a starting point. Adapt it with your lawyer: it is an example only. Save it as PDF.
3. Choose one PDF per language you use (English, French, Spanish), at least one. Each file is up to 10 MB and must open without a password.
4. For your first contract, tick the box if current customers should sign it too; their accounts keep working meanwhile. For a later version, tick the box only to ask everyone to sign again; otherwise the new version applies to new accounts.
5. Choose **Upload**. Each upload is a new version; earlier versions and signed copies never change.

## When a customer signs
- A new account shows **Waiting for the customer's signature**. Nothing can be charged to it until the customer signs. The customer receives an email with a link, and reminders after 3 and 7 days.
- At the counter, the account page shows a QR code: the customer scans it with their phone, signs in to the portal and signs there.
- Raising the limit or changing the terms waits for the customer's signature; the account keeps its signed figures meanwhile. Lowering the limit applies at once and is still sent for signature.
- Once signed, the account page shows who signed and when, with the **Signed copy (PDF)**: your contract, the account terms and a signature page with the date, time, device address and browser. The customer receives the same copy by email.
- On **Credit**, the **Not signed** link lists the accounts still waiting.

## Good to know
An electronic signature is generally valid when the person agrees to sign electronically, clearly means to sign and receives a copy; these steps cover that. This is not legal advice: have your contract checked by a lawyer, especially any interest rate.

## Worked example
For a new contract version, upload the intended PDFs and decide deliberately whether existing customers must sign again. On the account page, inspect the waiting/signature state and the signed copy. When increasing a customer's limit or changing terms, distinguish the newly proposed terms awaiting signature from the figures that are currently signed and usable.

## If the next action is unavailable
Uploading a contract does not sign it for a customer. Do not let staff imitate the customer's signature on a training or live account. A QR code or emailed link is an entry to the customer's own signing process; it is not evidence that the document has been accepted.

## On this screen
1. English (PDF) EN; 2. French (PDF) FR; 3. Spanish (PDF) ES.

[![The credit contract and signatures](/help/media/operations-v2/en-credit-contract.png)](/help/media/operations-v2/en-credit-contract.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
