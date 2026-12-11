---
slug: staff-and-partners
title: Staff notice and partner agreement
summary: Publish what {brandName} records about its staff, have partner and support agents accept an agreement, and see who did.
section: team-and-company
order: 303
permissions: [ops.legal.view]
conditions: []
routes: [/staff/legal/staff-documents]
related: [legal-settings, keeping-data]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/StaffDocumentsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/StaffNoticePage.razor
  - src/Operations/Vixly.Operations.Application/CustomerTerms/OperationsStaffDocuments.cs
updated: 2026-12-03
review: ok
---

Two documents protect the people who work in {brandName}'s workspace and the customers whose data they see. Both are written and published in **Terms and privacy**, like the customer terms.

## Staff notice
The **Staff notice** says what the company records about its staff: sign-ins, devices and countries, the changes each person makes, and driver positions during rounds. After a version is published, every staff member except the Owner sees it at their next page and selects **I have read it** before going further. They read each new version once.

## Partner and support agent agreement
The **Partner and support agent agreement** covers confidentiality and the use of customers' data. Partner agents and staff with support lookup rights (who are not the Owner or an Administrator) must accept it before their access opens: they tick the box and select **I accept**. Each new version is accepted again.

## Steps
1. Open **Terms and privacy**, choose the kind, and start a new version from the starting text.
2. Complete every point written between double brackets, in English at least, then in French and Spanish if your staff read them.
3. Publish. Nothing is emailed; people see it at their next page.
4. Open **Staff and partners** in the Legal chapter to follow it. **Read by** or **Accepted by** lists each person with the time, language and IP address; **Not yet** lists who is still expected.

## Good to know
- Each record keeps the version and a fingerprint of the exact text shown, so it proves what the person read.
- Someone who prefers not to accept can sign out; their access stays closed until they accept.
- The starting texts are a starting point, not legal advice: have them checked by your lawyer.
