---
slug: roles-and-warehouses
title: Understand roles and warehouse scope
summary: A role describes work a person can do for your company.
section: team-and-company
order: 40
permissions: [ops.roles.view]
conditions: []
routes: [/staff/roles, /staff/roles/{roleId:guid}, /staff/roles/new]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/RolesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/RoleFormPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
updated: 2026-11-11
review: ok
---

A role describes work a person can do for {brandName}. Where that role is assigned determines which branch or warehouse it covers.

## Steps
1. Open **Roles** and review role names, active state and how many people hold each role.
2. Open a role to inspect the work it includes when its detail action is offered.
3. Compare the role with the person's actual duties. A role name alone is not a complete description of its contents.
4. Read the company-only explanation on the role form. Company-level tasks do nothing when a role is assigned only to a branch or warehouse.
5. When reviewing a staff record, compare each role with its assigned scope, not just the role name.
6. Keep the built-in Administrator role distinct from custom roles: its contents cannot be edited. Use the specific offered editing or assignment controls only for the approved change.

## What happens next
Changing a role can affect everyone holding it. Changing one person's scope affects where they work; it does not create a new role.

## Worked example
A receiving role assigned at MIA covers that warehouse's work; the same role assigned company-wide can cover a wider area. Inspect the permissions listed in the role, then inspect the person's grant and its scope. A company-only task still requires a company-level grant, even if its permission is present in a role assigned to a warehouse.

## If the next action is unavailable
Editing one shared role can affect every person who holds it. Granting a role to one person is a different change from editing the role's contents. The built-in Administrator role is fixed. Choose a role name that describes the actual job, but inspect the permissions rather than treating a reassuring name as proof of limited access.

## On this screen
1. Name; 2. See the staffcompany level only.

[![Understand roles and warehouse scope](/help/media/operations-v2/en-roles-and-warehouses.png)](/help/media/operations-v2/en-roles-and-warehouses.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
