---
slug: data-requests
title: Answer a customer's data request
summary: Log a customer's request about their personal data, export it, anonymise it and keep a dated record.
section: team-and-company
order: 300
permissions: [ops.legal.view, ops.data_requests.handle]
conditions: []
routes: [/staff/legal/requests, /staff/legal/requests/{requestId:guid}]
related: [legal-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/DataRequestsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/DataRequestPage.razor
  - src/Operations/Vixly.Operations.Infrastructure/Legal/OperationsPersonData.cs
updated: 2026-12-03
review: ok
---

Customers may ask {brandName} to see, correct or delete the personal data it holds about them, or object to a use. {brandName} answers as the business responsible for that data. Open **Data requests** in the Legal chapter to log each request, act on it and keep the proof of what was done and when.

## Steps
1. Under **Log a request**, enter the customer's code, email or phone in **Customer code, email or phone**, choose **What they ask**, the date it was **Received** and **What was asked**, then select **Log the request**. The deadline follows the answer period in **Legal settings**.
2. To send the customer their data, open the request and select **Export this person's data**. You confirm with your code, and a ZIP of CSV files downloads: their account, shipments, invoices, payments, tickets, claims, terms acceptances and more. Photos and signatures are not included.
3. To delete their data, tick **I understand this cannot be undone.** and select **Anonymise this person**. Names, email, phone and address are replaced, sign-ins and the text message log are removed, and the account is closed. Shipment and invoice numbers, amounts, dates, taxes, payments and terms acceptances stay, because the law needs them.
4. Anonymising is refused while the customer has a shipment on its way, money owed or an open claim; the page says which. Finish those first.
5. Use **Add to the record** for notes, and mark the request **Answered** or **Closed** when done.

## Good to know
Lines are added, never changed. A request is **Overdue** when its deadline passed and it is still open. Exporting and anonymising need the right to answer data requests; the Legal and compliance role has it.
