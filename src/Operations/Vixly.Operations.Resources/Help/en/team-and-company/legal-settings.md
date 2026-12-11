---
slug: legal-settings
title: Legal settings and the emails you send
summary: Decide whether customers can sign up before your privacy notice is published, set the answer period, and read every email sent in your name.
section: team-and-company
order: 301
permissions: [ops.legal.view, ops.customer_terms.manage]
conditions: []
routes: [/staff/legal/settings, /staff/legal/emails]
related: [data-requests]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/LegalSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/LegalEmailsPage.razor
updated: 2026-12-03
review: ok
---

The Legal chapter gathers what {brandName}'s lawyer or compliance person works with: **Terms and privacy**, **Data requests**, **Legal settings** and **Emails we send**. The Owner gives the Legal and compliance role to whoever handles these matters.

## Privacy notice before sign-up
Telling people how you use their data before you collect it is the usual practice, and expected by law in many places. Under **Legal settings**, the box **Customers can sign up only once our privacy notice is published** makes the portal refuse new accounts until a privacy notice is published under **Terms and privacy**. It is on for new companies. A company that already worked without it keeps it off until the Owner decides, and staff with the legal or terms right see a reminder at the top of every page until it is turned on. While it is on and no notice is published, the reminder says customers cannot sign up.

## Answer period
**Days to answer a data request** sets the deadline of each new request, 30 by default. Your lawyer confirms the right period for your customers' countries.

## Steps
1. Open **Legal settings**, tick or untick the box and set the days.
2. Select **Save** and confirm with your code.
3. Open **Emails we send** to read every email and text message sent in your company's name, in English, French and Spanish, with the server each one uses. The wording cannot be changed here; ask your provider when something must change.
