---
slug: service-providers
title: Keep the register of service providers
summary: Record the outside services Vixly relies on and tell the companies before a new one handles their data.
section: legal
order: 40
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/providers]
related: [data-requests, incidents]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/ServiceProvidersView.razor
  - src/Platform/Vixly.Platform.Domain/Compliance/PlatformServiceProvider.cs
updated: 2026-12-03
review: ok
---

Open **Legal and compliance**, then **Service providers**. The register lists every outside service Vixly relies on: what it does, the data it receives, the country where it works, whose account it runs on, a link to its contract and its dates. A provider is never deleted. When you stop using one, give it an end date and it stays in the register as history.

The Data Processing Agreement promises the companies notice before a new provider handles their data. Vixly enforces that promise: a provider marked **Handles company data** cannot start sooner than the notice period set under **Legal periods**, and every active company owner receives an email in their own language as soon as you add it. The public legal page lists the providers that handle company data today.

## Steps
1. Under **Add a provider**, fill in the name, what it does, the data it receives, the country as two letters and whose account it runs on. Add the contract link if you have one.
2. Choose **Starts on**. Tick **Handles company data** when the provider receives the companies' data.
3. For a provider that was already in use before this register, tick **Already in use before this register (no notice sent)**. No email goes out and any start date is accepted.
4. Select **Add a provider** and confirm with your second factor.
5. When a company objects, enter its **Company code** and a note on the provider's row, then select **Record an objection**.
6. To stop using a provider, choose the date under **End** and select **End**.

## Good to know
The first time, enter the providers the compliance audit found: the hosting company, the network and protection service, the card payment processor, the map tile service, the email and support services and the uptime monitor. Check each one's contract and country with the provider before you save.
