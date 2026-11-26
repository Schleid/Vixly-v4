---
slug: terms
title: Read and accept the company's service terms
summary: The legal page shows service terms awaiting acceptance for your company.
section: team-and-company
order: 80
permissions: [ops.company.view]
conditions: []
routes: [/staff/legal]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/LegalPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsAccountEndpoints.cs
updated: 2026-11-11
review: ok
---

The legal page shows service terms awaiting acceptance for {brandName}. Only the company owner can accept them for the company.

## Steps
1. Open **Terms of Service** and review the version and any acceptance deadline.
2. Read **What changed** and the list of included documents where shown.
3. Open **Read the Terms (PDF)** and read the actual terms before making a decision.
4. If you are reviewing on behalf of the owner, pass them the version and deadline; do not use another person's account to accept.
5. The owner may select **I have read these Terms and accept them for my company.** and choose **Accept** only after deciding to accept the terms for the company.
6. Check the resulting legal status and whether anything still awaits acceptance.

## What happens next
The page can explain that an overdue deadline makes company work read-only until acceptance. Reading or downloading the terms is not acceptance and does not clear that requirement.

## Worked example
The owner opens the terms version awaiting acceptance, reads the PDF and included documents, and reviews the change summary and deadline. Only after deciding for the company does the owner select the acceptance statement and submit. Reopen the legal page to confirm whether the current version is accepted or another item remains due.

## If the next action is unavailable
Reading the PDF and selecting a language are not acceptance. A colleague can review and inform the owner but must not accept through the owner's account. If a deadline has made work read-only, follow the actual legal acceptance process; changing unrelated settings or refreshing the page does not satisfy it.

## On this screen
1. I have read these Terms and accept them for my company.; 2. Accept.

[![Read and accept the company's service terms](/help/media/operations-v2/en-terms.png)](/help/media/operations-v2/en-terms.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
