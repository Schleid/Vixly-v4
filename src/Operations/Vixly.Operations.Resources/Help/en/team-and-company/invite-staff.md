---
slug: invite-staff
title: Invite a staff member
summary: Invite each person to use their own account at your company.
section: team-and-company
order: 10
permissions: [ops.staff.invite]
conditions: []
routes: [/staff/people]
related: [roles-and-warehouses, first-sign-in]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
updated: 2026-11-11
review: ok
---

Invite each person to use their own account at {brandName}. Choose the intended role and work area before sending an invitation.

## Steps
1. Open **Staff** and expand **Invite a person** when the invitation form is available.
2. Enter **Full name**, **Email** and **Language of the emails**. Check the email with the intended person.
3. Choose **Role** deliberately; no role is preselected. Check the work included in that role.
4. Choose **Where**: the whole company, a branch or a warehouse. Company-only work cannot be enabled by a warehouse-scoped role.
5. Review the person and scope, then choose **Send the invitation**. The person completes their own account setup from the invitation.
6. If the resend form is offered on an invited person's record, correct a mistyped address and use **Send the invitation again**. The new invitation replaces the old link.

## What happens next
An invitation is not proof that setup is complete. Check the person's status before assigning work and never forward one person's invitation to another.

## Worked example
Invite a warehouse clerk using that person's verified email, the intended email language, a deliberately selected clerk role and the warehouse where they work. Review the scope before sending: whole company is broader than one warehouse. The person follows their own invitation and completes account setup; afterwards, open their staff record to check status and assigned roles.

## If the next action is unavailable
No role is chosen in advance. If the address was mistyped or the link expired, use the offered resend form on the invited record instead of creating another person. The replacement invitation supersedes the earlier one. Do not give Administrator simply because a clerk cannot find a task; review the actual role and work scope.

## On this screen
1. Search; 2. Invite a person +; 3. Full name.

[![Invite a staff member](/help/media/operations-v2/en-invite-staff.png)](/help/media/operations-v2/en-invite-staff.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
