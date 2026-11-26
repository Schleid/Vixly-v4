---
slug: invite-a-partner-agent
title: Invite a destination partner agent
summary: A partner agent works at a partner-operated warehouse for your company.
section: team-and-company
order: 20
permissions: [ops.staff.invite]
conditions: [partner_agents]
routes: []
related: [partner-agents-at-a-glance, branches-and-warehouses]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffListPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
updated: 2026-11-11
review: ok
---

A partner agent works at a partner-operated warehouse for {brandName}. Use the partner invitation rather than an ordinary company-wide staff invitation.

## Steps
1. Open **Staff** and expand **Invite a partner agent** when partner warehouses are available.
2. Enter the person's name, email and email language. Verify that this is the person who will use the account.
3. Choose **Partner’s warehouse** and compare it with the partner's actual destination work.
4. Review the explanation of partner work before choosing **Send the invitation**.
5. Ask the invited person to complete their own account setup and check the warehouse shown when they sign in.
6. If no partner warehouse is offered, verify the warehouse setup through the normal location workflow rather than choosing an unrelated warehouse.

## What happens next
Partner work is restricted to the assigned warehouse. It includes the destination tasks granted there; taking payments also depends on the company's partner-money setting. It does not open unrelated customer records, company prices or staff administration.

## Worked example
For a partner-operated pickup point, choose the partner invitation on the staff page and select that exact partner warehouse. Verify the person's name, email and language before sending. After they complete setup, their work should correspond to destination receiving, customs, pickup or delivery tasks at that assigned warehouse, as granted.

## If the next action is unavailable
An ordinary staff invitation with company-wide access is not a replacement for a partner invitation. If there are no partner warehouses to choose, check the warehouse's actual operator and partner setup. Taking customer money is separate from ordinary partner work and appears only where partner money handling is enabled.

## On this screen
1. Search; 2. Invite a person +; 3. Full name.

[![Invite a destination partner agent](/help/media/operations-v2/en-invite-a-partner-agent.png)](/help/media/operations-v2/en-invite-a-partner-agent.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
