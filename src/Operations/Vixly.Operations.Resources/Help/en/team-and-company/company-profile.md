---
slug: company-profile
title: Review your company's details
summary: The company page holds the business profile and contacts for your company.
section: team-and-company
order: 60
permissions: [ops.company.view]
conditions: []
routes: [/staff/company, /staff/company/export]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/CompanyPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCompanyEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Components/Settings/DataExportPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDataExportEndpoints.cs
updated: 2026-11-26
review: ok
---

The company page holds the business profile and contacts for {brandName}. The legal name follows a different process from ordinary profile details.

## Steps
1. Open **Company** and check the legal and trading names.
2. Review address, contact people, email, phone, company language and time zone.
3. Where profile editing is offered, correct the ordinary details and use **Save**. Review what was saved before leaving.
4. For a legal-name change, use the request form only when offered. Enter the proposed legal name, reason and suitable proof, then **Send the request**.
5. Review the request status afterward. A submitted request is not an approved legal-name change.
6. Use **Withdraw the request** only for an offered pending request that should no longer be considered.

## What happens next
Ordinary profile details can save directly; a legal-name request waits for review. These company details differ from the website's published display name and branding.

## Worked example
For an ordinary address or trading-name correction, use the available profile fields and save, then verify the new details. For a legal-name change, enter the proposed legal name, reason and supporting proof in its separate request. Track that request's status rather than assuming a submitted document changed the legal name immediately.

## If the next action is unavailable
Company language and time zone affect company presentation and date interpretation; check them deliberately rather than accepting an accidental value. Legal identity is different from the website's display name. A pending change can require review or withdrawal; repeatedly submitting the same proof is not the same as an approved legal change.

## Export your company's data
The Owner can download all of the company's records. Open **Export your data** on the company page and use **Prepare the export**. The file is prepared in the background and an email says when it is ready; then use **Download the export**. Your authenticator code is asked again to start and to download. The ZIP holds one CSV file per table and a README that explains them; passwords, keys and uploaded files are left out. The file is deleted after 7 days. Other staff do not see this tab.

## On this screen
1. Trading name; 2. Email; 3. Phone (international form, +…).

[![Review your company's details](/help/media/operations-v2/en-company-profile.png)](/help/media/operations-v2/en-company-profile.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
