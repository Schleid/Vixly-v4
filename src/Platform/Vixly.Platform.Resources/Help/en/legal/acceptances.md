---
slug: acceptances
title: Check who accepted the Terms
summary: See every company's acceptance of the Terms of Service, find the ones missing and export the list.
section: legal
order: 20
permissions: [platform.legal.view]
conditions: []
routes: [/legal/acceptances]
related: [email-catalogue]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Legal/LegalAcceptancesView.razor
  - src/Platform/Vixly.Platform.Web/Endpoints/PlatformLegalEndpoints.cs
updated: 2026-12-03
review: ok
---

Open **Legal and compliance**, then **Acceptances**. The list shows every time a company accepted the Vixly Terms of Service, newest first: the company, the version and language of the file, how it was accepted, when, who accepted it, and the proof kept with it.

The proof is what you need in a dispute. The fingerprint (SHA-256) identifies the exact file the company accepted; open the version to download that file. The IP address and the browser are those of the person who clicked. A signed paper is shown when staff recorded an acceptance on paper.

## Companies missing an acceptance
A warning at the top lists companies that signed up and became active with no acceptance on record. This happens when the version named at sign-up, or its file in the owner's language, could not be found. The menu shows how many there are next to **Acceptances**. Ask the owner to accept the current Terms in Operations, or record a signed paper on the company page.

## Steps
1. Narrow the list with **Search**, the version and **How**, then select **Apply**.
2. Open a version to read the exact file accepted.
3. Select **Export to CSV** to download the same rows for your records. The file holds names and IP addresses, so keep it safe; each export is written to the audit.
4. Use **Acceptance register** to see which companies still have to accept the version in force and to send reminders.

## Who sees this
Holders of the right to view legal documents, including the **Legal** role. The page is hidden from everyone else.
