---
slug: usage-counts
title: Follow usage counts
summary: See how many staff, customers and shipments each company has, for any range, and export the figures.
section: insights
order: 10
permissions: [platform.usage.view]
conditions: []
routes: [/usage]
related: [trial-emails]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Usage/UsageView.razor
  - src/Platform/Vixly.Platform.Web/Endpoints/PlatformUsageEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Hosting/OperationsUsageCountsWorker.cs
updated: 2026-12-09
review: ok
---

Open **Insights**, then **Usage**. The page shows, for the range you choose, the figures of every company together and one line per company. It is meant to follow trials, see when a company outgrows its plan and know the size of the platform.

Numbers only. Each company's site sends its counts every hour: staff, invitations, staff who signed in during the last 30 days, partner and support agents, customers and shipments. No name, email or other detail reaches Control, and the page does not open the company's records.

## What the figures mean
- **Staff**, **Active staff** and **Customers** stand at the end of the range; the small figure next to them is the change since its start.
- **New customers** and **Shipments** are added up over the range. Cancelled shipments are left out.
- **Companies** counts the companies listed: in trial, active, and those that started or ended in the range.
- A note says *Counts missing for* a number of days when a company's site was asleep or offline; the missing days arrive by themselves within the next hours. *No count since* means the company has stopped sending.

## Steps
1. Choose a quick range such as **Last 30 days** or **This month**, or set **From** and **To**.
2. Narrow the list with **Plan**, **Status**, **Country**, **Search**, **In trial** or the trial ending soon box, then select **Apply**. The overall figures and the chart follow the filters.
3. Pick a figure above the chart. Long ranges show one bar per week or per month.
4. Select a column title to sort the list.
5. Select **Export to CSV** to download the figures and one line per company. Each export is written to the audit.

The address of the page keeps the range and the filters, so you can bookmark it or send it to a colleague who has the right.

## Customer counts
Customers are counted only once the Terms that disclose these counts are in force. Until then the customer columns stay empty. Someone with the right to turn them on uses **Turn customer counts on** at the top of the page; companies send their customer figures within the hour.

## Trial emails
Staff who hold **See usage counts** can also receive emails about the companies in trial; see *Receive the trial emails*.

## Who sees this
Holders of **See usage counts**: the **Administrator**, **Technical** and **Marketing** roles, and any role TechCrafters' administrator gives it to. The menu item is hidden from everyone else. Managing companies does not give access to this page, and this page gives no access to the company records.
