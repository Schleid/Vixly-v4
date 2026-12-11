---
slug: keeping-data
title: Keeping data: how long each kind is kept
summary: Set how long closed accounts, photos and signatures, conversations and the text message log are kept, and see each night's clean-up.
section: team-and-company
order: 302
permissions: [ops.legal.view]
conditions: []
routes: [/staff/legal/retention]
related: [data-requests, legal-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/RetentionPage.razor
  - src/Operations/Vixly.Operations.Application/Legal/OperationsRetentionCleanup.cs
updated: 2026-12-03
review: ok
---

Under **Keeping data** in the Legal chapter, you choose how long {brandName} keeps four kinds of personal data. A kind left empty is kept until you decide. Your lawyer confirms the periods for your customers' countries and for the tax and transport records you must keep.

## What each period removes
- **Closed customer accounts**: the account is anonymised as for a data request, counted from the day it was closed. Names, email, phone and address are replaced; shipments, invoices, payments and terms acceptances stay. An account with a shipment on its way, money owed or an open claim waits until that ends; the clean-up counts it as **Waiting**.
- **Parcel and delivery photos, signatures**: photos of parcels, and the photo and signature taken at the door or at the counter, are deleted. The parcel and the delivery record stay.
- **Ticket and claim conversations**: the messages of resolved tickets and closed claims are removed, counted from when they ended. The ticket or claim, its steps and its amounts stay.
- **Text message log**: the log of text and WhatsApp messages sent to customers is deleted.

Driver positions are always kept seven days, then deleted; that period is fixed.

A new privacy notice started from the starting text under **Terms and privacy** is filled with these periods, and with the answer time from the legal settings. A kind left empty stays a point to complete before publishing.

## Steps
1. Open **Keeping data** and type a number of months for each kind you want to clean up, from 1 to 120. Leave a kind empty to keep it.
2. Select **Save** and confirm with your code.
3. When a period is new or shorter, the page first shows how many records it would remove today. Nothing is removed yet. Select **Save and remove at night** to confirm.
4. Each night the clean-up applies the periods, a batch at a time. **Last clean-ups** lists every run with what it removed.

Only staff with the legal manage right can change the periods; the legal view right shows the page read only. Every change and every run is recorded in the audit.
