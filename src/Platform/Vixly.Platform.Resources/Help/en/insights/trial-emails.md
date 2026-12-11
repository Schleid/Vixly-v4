---
slug: trial-emails
title: Receive the trial emails
summary: Choose the weekly summary and the alerts about companies in trial, and set when they go.
section: insights
order: 20
permissions: [platform.usage.view]
conditions: []
routes: [/usage/settings]
related: [usage-counts]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Account/MyUsageAlerts.razor
  - src/Platform/Vixly.Platform.Web/Features/Usage/UsageAlertSettingsPanel.razor
  - src/Platform/Vixly.Platform.Web/Components/Pages/TrialEmailsSettingsPage.razor
  - src/Platform/Vixly.Platform.Application/Usage/PlatformUsageAlertClock.cs
updated: 2026-12-10
review: ok
---

Staff who hold **See usage counts** can choose to receive emails about the companies in trial. Open **My account** and select **Receive the trial emails**; select **Stop the trial emails** to stop. Nobody receives them until they choose to.

- A weekly summary on Monday morning lists every company in trial with its figures for the last 7 days; those that need attention come first.
- **Trial going cold**: no staff member of the company has signed in for a number of days.
- **Trial ending soon**: a number of days before the trial ends, saying whether a card is saved for automatic charging.
- **Trial taking off**: the company made its first shipment, or reached a number of customers.

Each email goes once per company and trial, holds numbers only and links to the Usage page filtered on the company. Someone with the right to turn customer counts on sets the emails under Settings, **Trial emails**: each one can be turned off, the numbers of days and customers changed, and the summary's hour and time zone chosen; then select **Save the trial emails**.

## Who receives them
Holders of **See usage counts** who chose them. The settings are changed by those who can turn customer counts on.
