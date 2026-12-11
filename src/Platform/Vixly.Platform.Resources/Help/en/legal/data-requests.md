---
slug: data-requests
title: Handle data requests that reach TechCrafters
summary: Log a request about personal data, forward it to the company concerned and keep a dated record until it is closed.
section: legal
order: 50
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/requests, /legal/requests/{RequestId:guid}, /legal/settings]
related: [service-providers, incidents]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/DataRequestsView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/DataRequestView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/ComplianceSettingsView.razor
updated: 2026-12-03
review: ok
---

People sometimes write to TechCrafters about their personal data: to see it, correct it, delete it or object to a use. Open **Legal and compliance**, then **Data requests**, to log each one and follow it to the end. The menu shows how many requests are past their deadline.

Two cases exist. A request about a company's data belongs to that company, which decides as the controller; TechCrafters forwards it under the Data Processing Agreement. A request about TechCrafters' own data, such as a staff contact or a sales lead, is answered by TechCrafters under its Privacy Policy.

## Steps
1. Under **Log a request**, enter the date it was **Received**, **Who asked**, how to reach them, how it arrived and what they ask.
2. For a company's data, enter its **Company code**; leave it empty for TechCrafters' own data. Write what was asked, then select **Log a request**. The deadline follows the answer period under **Legal periods**.
3. On the request's page, use **Add to the record**. Choose **Forwarded to the company** to email the company's owner the request, **Answered** when the person has their answer, or **Closed** when nothing is left. A closed request can be reopened.
4. Attach a file when useful, such as the letter received or the answer sent.

## Good to know
Lines are added, never changed, so the record shows who did what and when. A request is **Overdue** when its deadline passed and it is neither answered nor closed. The periods are proposals until TechCrafters' lawyer confirms them under **Legal periods**.
