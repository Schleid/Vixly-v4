---
slug: incidents
title: Record a security incident
summary: Open an incident, follow its deadlines, tell the companies affected and keep the evidence.
section: legal
order: 60
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/incidents, /legal/incidents/{IncidentId:guid}]
related: [service-providers, data-requests]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/IncidentsView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/IncidentView.razor
updated: 2026-12-03
review: ok
---

When something may have exposed personal data, open **Legal and compliance**, then **Incidents**, and record it at once. The record shows two deadlines worked out from the moment the incident was found: when the companies must be told (the Data Processing Agreement says without undue delay, within 72 hours where possible) and when the authorities may need to be told. Both periods come from **Legal periods** and stay fixed on the incident once it is open.

## Steps
1. Under **Open an incident**, enter **Found (UTC)**, a short title, what happened and the data affected, then select **Open an incident** and confirm with your second factor.
2. On the incident's page, check **Tell the companies by** and **Tell the authorities by**.
3. For each company affected, enter its **Company code** and select **Add the company**.
4. Write the **Text of the notice**, then select **Tell the companies**. Each company not yet told receives an email to its owner with your text, and the record keeps the exact text and the time for each one. A company is never told twice.
5. Use **Add to the record** for notes, a **Decision** or **Evidence** with a file. Choose **Closed** when the incident is over; reopen it if more work is needed.

## Good to know
Opening, changing and closing an incident needs the right to record compliance work. Lines are added, never changed. Telling the authorities is done outside Vixly; record when and how in a note.
