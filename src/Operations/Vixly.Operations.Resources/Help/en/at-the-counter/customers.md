---
slug: customers
title: Find a customer and read their record
summary: Search the customer list and confirm identity before opening shipments or account details.
section: at-the-counter
order: 40
permissions: [ops.customers.view]
conditions: []
routes: [/staff/customers, /staff/customers/{customerId:guid}]
related: [workspace-at-a-glance, customer-accounts]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCustomerEndpoints.cs
updated: 2026-11-11
review: ok
---

The customers list brings together the customer records available to you at {brandName}. Confirm identity before using a record: similar names do not mean two results belong to the same person. Keep customer contact and account information within the work needed to answer their request.

## Steps
1. Open **Customers**. Enter a name, email, phone or customer code in **Name, email, phone or code** and choose **Search**.
2. Compare the result's name, code and contact details. Open the intended customer rather than the first matching name.
3. Read their current status and the details shown on the record. Check the customer's shipments and incoming packages when those sections are available.
4. Use an offered edit or account action only after confirming what the customer needs. A record you can view does not mean every field or account action can be changed.
5. Return to the list or use **Clear** to start another search.

## What happens next
Searching does not register a new customer or change an existing one. If results are empty, check spelling and use the exact phone, email or code supplied by the customer. Avoid creating a duplicate record simply because a name search was unsuccessful. At the drop-off counter, use its customer search to continue the physical visit.

## Worked example
Use the customer's code, phone or email to locate Ana, then compare the returned name and contact information before opening her record. Read her current status and the relevant shipment or account area. Search results are not permission to edit every part of the record: use the available task-specific section for a correction, invoice, shipment or credit question.

## If the next action is unavailable
Do not create another customer because a filter or a misspelled phone hides the existing record. Broader list access and exact customer lookup are different tools. If the requested action is absent, follow the task shown for the current record; do not borrow another person's account or confuse a suspended customer with an account merely awaiting email verification.

## On this screen
1. Details; 2. Incoming packages; 3. Shipments.

[![Find a customer and read their record](/help/media/operations-v2/en-customers.png)](/help/media/operations-v2/en-customers.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
