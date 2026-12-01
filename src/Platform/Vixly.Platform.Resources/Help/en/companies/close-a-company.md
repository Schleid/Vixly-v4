---
slug: close-a-company
title: Deactivate a company
summary: Deactivate a company after reviewing its account and current status.
section: companies
order: 43
permissions: [platform.tenants.deactivate]
conditions: []
routes: [/company-data/settings]
related: [company-page]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantLifecycle.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantMoves.cs
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantLifecyclePresenter.cs
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantDataExport.razor
  - src/Platform/Vixly.Platform.Web/Features/CompanyData/CompanyDataSettingsForm.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantDataDeletion.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantSummary.razor
updated: 2026-11-27
review: ok
---

Deactivate a company when its Vixly company account should no longer remain active. This action is available for draft, pending, active or suspended companies. It is different from a permanent ban.

## Steps
1. Open the correct company and review **Overview**. Confirm its identity and current status against the request you are handling.
2. Find **Access and status** and choose **Deactivate**. Only moves available from the current status are offered on this panel.
3. Enter **Reason**. Keep the explanation factual and suitable for the internal account history.
4. Choose **Deactivate** in the confirmation form. Confirm your identity when requested and wait for the result before leaving the page.

## What happens next
The company becomes deactivated and the change remains in its history. Do not describe the action as deleting the company's records. A later reactivation is a separate decision with its own confirmation.

If the action is unavailable, reload the company and review its latest status. Use **Cancel** to leave an unfinished confirmation without applying the move.

## The company's data after it closes
Within 30 days after the account ends, the company may ask for all its data. On the company page, **Data export** shows the requests; choose **Prepare a data export**. Operations prepares the file and emails a download link to the Owner on file; the link works for 7 days. The section then shows where the link was sent and until when, or why it failed. You never see the data or the link. One export at a time.

The days to ask, and the payment rule, are under **Company data** (staff allowed to manage company data only). With **Apply the payment rule to exports and deletion** on, a company that owes money gets no export: **Prepare a data export** says how much is owed, and the days to ask then count from the day the account is settled. Turn the rule on only once the terms with companies say so.

## Deleting the data
With **Close and delete companies automatically** on in **Company data**, Control closes an open company whose subscription ended and was not renewed, after the days you set. When a company is closed, its data is scheduled for deletion and its Owner is emailed, then reminded before the deletion. With the payment rule on, a company that still owes money waits for payment, but no longer than the days you set; then its data is deleted anyway. On the company page, **Data deletion** shows the dates and where the deletion stands. To stop it, for a dispute for example, write a **Reason for the hold** and choose **Put on hold**; **Lift the hold** lets it continue. Reopening the company cancels the deletion, until the deletion has started. On the day, Operations deletes the company's records and files in the background, then **Data deletion** shows **Deleted on**, **Records removed** and **Files removed**. Within the hour, Control clears its own records (**Control's records cleared**) and keeps only what invoices, payments and tax need. The company then shows **Data deleted** and can never be reopened. Only staff allowed to manage company data see this section.
