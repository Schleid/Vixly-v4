---
slug: manage-a-staff-account
title: Manage a staff account's status
summary: Account controls affect another person's access to your company.
section: team-and-company
order: 30
permissions: [ops.staff.lock, ops.staff.suspend, ops.staff.reactivate, ops.staff.deactivate, ops.staff.reset_second_factor, ops.staff.end_sessions]
conditions: []
routes: [/staff/people/{userId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
updated: 2026-11-11
review: ok
---

Account controls affect another person's access to {brandName}. Verify the person and purpose before changing status or ending sessions.

## Steps
1. Find the person under **Staff** and open their record. Compare name, email, current status and roles.
2. Review **Account and security**. Only the operations available for this account are offered; your own account and the owner have additional restrictions.
3. When a status change is offered, choose the intended state in **Change the status**, enter **Reason** and submit that action.
4. Use **Sign out everywhere** only when the intended action is ending current sign-ins; this does not replace choosing the correct account status.
5. Use **Reset the authenticator app** only for a verified recovery need. The person must set up their own authenticator afterward.
6. Read the result and reopen the person's record to check the state before reporting the account change complete.

## What happens next
Ending sessions, changing status and resetting an authenticator do different jobs. Do not reset authentication merely to solve a missing menu item.

## Worked example
When a staff member should temporarily stop working, open the correct person's record and choose the appropriate available status with a factual reason. When the purpose is ending active sign-ins, use that specific session action. When the person lost their authenticator, verify the recovery request and use the offered authenticator reset; the person sets up their replacement themselves.

## If the next action is unavailable
Status, active sessions and authenticator enrollment are separate. Resetting an authenticator does not create a missing warehouse assignment, and ending sessions does not explain an appropriate account-status decision. Review the saved state and the correct person after confirmation. The owner and your own account have additional restrictions; do not use another account to bypass them.

## On this screen
1. Change the status; 2. Reason; 3. Change the status.

[![Manage a staff account's status](/help/media/operations-v2/en-manage-a-staff-account.png)](/help/media/operations-v2/en-manage-a-staff-account.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
