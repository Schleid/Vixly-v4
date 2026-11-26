# Who sees what: the place rule and its check (2026-11-07)

## The rule (owner, 2026-11-07)

**Where you work is what you see.** Keep the app simple: no new permission system. A role is given for the whole company, a branch, or one warehouse, and that level limits the data. "A clerk in Les Cayes has nothing to do with deliveries in Cap Haitian."

- One warehouse (clerk, warehouse worker, driver): that warehouse only.
- A branch (branch manager): every warehouse of the branch. The branch manager keeps its doing rights for now; a view-only branch manager was considered and set aside (too much added complexity for little gain today).
- The whole company (Owner, administrators, finance): everything.

Privacy therefore depends mostly on how roles are given. Someone working in one place must hold their role at that warehouse, not for the whole company.

## Step 1: who is set up how

`build/scripts/sql/one-off/2026-11-07-staff-roles-and-places.sql` (SELECT only). It lists every person, role and where it is given, and flags warehouse work (counter, pickup, receiving, arrivals, deliveries, payments, bundles, inspection, parcels, supplies, customs) given for the whole company or a branch to someone who is neither the Owner, an administrator nor a partner agent. It was tested on the full schema and on sample staff. Fixes are made in Staff, with no code.

## Step 2: does every page keep to the rule (code check)

There are 468 use cases. No leak was found.

- **Pages that read data (175).** 86 limit data to the warehouses the person covers. For example: shipments (origin or destination covered), parcels and photos, incoming, on hand, holds, inspection, bundles, dispatches, arrivals, pickup, deliveries and routes, events, invoices and documents, payments and cash drawers, tickets, claims, supplies, the dashboard counts, and reports. The rest use `RequireAsync`, which accepts only a right given for the whole company (settings, staff, roles, audit, company, customers list, credit, insurance, profit, bills), or are the customer's own portal data or public pages.
- **Customers.** Found by exact phone, email or customer code only (recorded, 120 an hour), as designed on 2026-10-29. The customer page shows only the shipments passing through the person's own warehouses.
- **Reports.** Run over the warehouses the person covers. Company-wide reports need the right for the whole company. Scheduled report emails run with each recipient's current rights. Managers' reports: see [manager reports](MANAGER-REPORTS-DESIGN-2026-11-07.md) (package 259).
- **Actions (about 290).** Each checks the record's warehouse, or needs a right for the whole company, or is a sign-in, device or public flow.

The check was made by reading the code (permission and scope calls per use case), not by a test per page.

## Noted, not changed

- The top search box says "Name, email, phone or code". A name only works for people with the company's customer list; others need the exact phone, email or code.
- Creating a customer (only when the plan has no customer portal) is allowed with the customer-management right at any level. Customers belong to the company, so this is not a place leak.
- Correction (later the same day): *Warehouse activity* does **not** count the destination steps. They carry no warehouse code, so its departed, arrived, ready, picked up, delivered and delivery-failed columns show 0. See the manager reports note, section 6. Fixed for new steps in package 260.
