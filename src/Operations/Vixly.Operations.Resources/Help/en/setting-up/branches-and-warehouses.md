---
slug: branches-and-warehouses
title: Branches and warehouses
summary: Branches and warehouses describe the places where your company works.
section: setting-up
order: 30
permissions: [ops.branches.view, ops.warehouses.view]
conditions: []
routes: [/staff/locations, /staff/locations/branch/{branchId:guid?}, /staff/locations/warehouse/{warehouseId:guid?}]
related: [customers-mailbox, storage-locations, printers]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/LocationsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/BranchFormPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/WarehouseFormPage.razor
updated: 2026-11-19
review: ok
---

Branches and warehouses describe where {brandName} works. A branch is a country or market you serve, for example United States or Haiti. Its warehouses are the real places there: mailbox, reception, storage, pickup points. A branch is neither "origin" nor "destination": your routes and each warehouse's roles decide what goes where.

## Steps
1. Open **Locations and contacts** and review the branch and warehouse lists available to you.
2. To add a country you serve, choose **Add a branch**: give a code and a name, choose its country, and, if the country requires it, its legal identity there (legal name, tax number, lines printed on invoices).
3. Leave **Main office (optional)** empty if the branch has no office of its own. Only a branch with an office can show on your website.
4. To add a place, choose **Add a warehouse**, choose its branch, then enter its code, name and address. The address must be in the branch's country.
5. Select the warehouse's actual roles and review the website visibility choice. Choose **Save** when editing is available.
6. For a town reached through a hub, choose that hub in **Served through**. Only a hub served through nobody is offered, and a hub itself stays on **No hub (direct)**: the field is greyed while **Hub (gateway)** is ticked. The hub's area is the hub and every warehouse served through it.

## Phone numbers per country
Under **Contacts per country**, choose **Add a contact**, pick the country and enter every number that reaches your call centre there, one per line, plus WhatsApp if you use it. Your website lists them on its *Contact* page (for the visitor's country) and on its Locations page, countries from A to Z. The email and hours customers see are set once for the whole company, in **Website** under **General contact**.

## What happens next
Invoices issued at a warehouse print its branch's legal identity when one is set, and the company's otherwise. Creating a warehouse does not set up shelves, printers or shipping prices; set those up separately. Website visibility and activity are separate choices; check both before telling customers to use an address.

## Worked example
Create the branch first, then place its warehouse under that branch with the correct address, country and operational roles. A receiving warehouse accepts inbound carrier boxes; a pickup point serves recipients. When a destination is served through a hub, select that actual hub rather than changing the destination address to the hub's address. Review the resulting location tree before assigning daily work.

## If the next action is unavailable
A warehouse name alone does not make it eligible for receiving or pickup. Check its roles, active state and relevant service setup. A wrong branch or country can affect routing and who sees the work; verify those choices before using the warehouse in new shipments.

## On this screen
1. Branches; 2. Warehouses; 3. Contacts per country.

[![Branches and warehouses](/help/media/operations-v2/en-branches-and-warehouses.png)](/help/media/operations-v2/en-branches-and-warehouses.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
