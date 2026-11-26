---
slug: audit-and-activity
title: Review history and sign-in activity
summary: History records business changes at your company; sign-in activity records account sessions.
section: team-and-company
order: 90
permissions: [ops.audit.view]
conditions: []
routes: [/staff/audit, /staff/activity]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/AuditPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/ActivityPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsSettingsEndpoints.cs
updated: 2026-11-11
review: ok
---

History records business changes at {brandName}; sign-in activity records account sessions. Choose the view that answers the question you are investigating.

## Steps
1. Open **History** to investigate a business change.
2. Choose the person, area and date range, then use **Search**.
3. Read when the action occurred, who performed it, what changed and the available details. Use older or newer pages where needed.
4. Open **Sign-in activity** to review account sign-ins instead of business changes.
5. Filter by the intended member and compare device, browser, country, sign-in and sign-out information.
6. Keep the relevant record reference when requesting follow-up. A history entry is evidence of a recorded action, not an instruction to repeat or undo it.

## What happens next
These views are read-only records. Unexpected activity should be investigated through the company's normal account-management process; do not infer a person's identity from a browser description alone.

## Worked example
For a disputed change, filter business history by the relevant area, person and date range, then read the entry's details. For a question about who signed in, use sign-in activity and the intended member instead. Keep the exact timestamp and record reference when requesting follow-up so another colleague can inspect the same event.

## If the next action is unavailable
A browser or country description is context, not proof of who physically used an account. Business history and account sessions answer different questions. These views do not undo actions or change security settings; establish what happened before choosing any separate corrective workflow.

## On this screen
1. Area; 2. From; 3. To.

[![Review history and sign-in activity](/help/media/operations-v2/en-audit-and-activity.png)](/help/media/operations-v2/en-audit-and-activity.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
