# Training data for staging - design note

| | |
|---|---|
| Plane | Operations; Control only tags the company |
| Status | **Agreed with the owner, 2026-11-06. Built 2026-11-06** (package 240, release notes §57); see section 9 |
| Company | Harbour Demo Logistics (`hdl`), already on staging, empty, on the Business plan |
| Owner answers (2026-11-06) | Mirror the real routes; a reset button; staging only; code, not a SQL script; **no area without data, so everybody has something to train on**; English; the fictional staff; the company's administrator loads and resets, at the end of each training, with no daily limit |

## 1. Outcome

A SuperUser tags Harbour Demo Logistics `training` in Control on staging. The company's administrator then opens **Settings → Training data** in Operations and chooses **Load training data**. A few minutes later the company looks like a courier that has been working for four weeks, with data in every area and shipments at every stage, so every trainee has something to practise on. At the end of each training the administrator chooses **Reset training data** and the company is back to the same starting point for the next group.

## 2. Decisions

- **T-1 Code, not SQL.** Every record goes through the real use cases, signed in as the company's administrator or as the customer. Prices, taxes, holds, tracking numbers, events and history are therefore exactly what production would produce, and the loader keeps working after every update. Only dates are moved back afterwards, as the existing development demo day already does.
- **T-2 Staging only.** Operations registers the loader, the reset and the *Training data* page only when the site runs as `Staging`. In Production none of it is registered, so it cannot run there.
- **T-3 Training companies only.**
  - A company qualifies when Control gives it the tag `training`. Tags already exist, so there is no database change.
  - Operations learns it from the company answer it already gets from Control, which gains one field: *training*. Production never reads it.
  - Load and reset refuse any company without the tag. The first load also refuses a company that already has customers or shipments.
- **T-4 The company's administrator.**
  - Only someone who edits the company's settings and its role permissions, company-wide, sees the page.
  - Reset asks them to type the company's slug.
  - Both actions are in the company's activity history.
  - There is no daily limit; one run at a time per company.
- **T-5 In the background.** The run takes a few minutes. The page shows that it is running, then the result: *Loaded 6 Nov, 01:10: 25 customers, 61 shipments*, or the step that was refused and why.
- **T-6 Nothing leaves the building.**
  - The fictional customers' emails end in `.invalid`, which the mail sender already skips.
  - Their phone numbers are in the 555-0100 to 555-0199 range, which is reserved for fiction.
  - Text notices are switched off for the company, and it has no API keys or webhooks.
- **T-7 People in the story, and no shared passwords.**
  - The loader adds about ten fictional staff members, one per job: clerk, cashier, dock, inspection, shelves, ship manager, hub, pickup, driver, support agent and finance. The work in the history is signed by them, so trainees see real names on events, approvals and runs, and the employee discount has someone to belong to.
  - These people have no password and no invitation, so nobody can sign in as them.
  - The Owner invites the real trainees and gives them roles as usual.
  - Three fictional customers can sign in to the customer portal, so trainees can see the portal with a full history: their packages, shipments, invoices, tickets and claims. Their password is made at random at each load or reset and shown once, on the *Training data* page, to the administrator who ran it. It is never written in any document and never the same twice.
  - Every other fictional customer cannot sign in. A trainee can still sign up as a customer of their own.
- **T-8 Fixed phone numbers.** Each fictional customer always gets the same phone number, so the trainer's sheet (section 5) never changes. Customer codes and tracking numbers are given at load time; the sheet says where to find them.
- **T-9 Dates.**
  - History is spread over the last 28 days.
  - "Today" situations are dated the day of the load: packages expected today, a delivery run, a dispatch landing. So load or reset on the morning of the training.

## 3. The company (mirrors the real routes)

| | |
|---|---|
| Branches | United States (US) and Haiti (HT) |
| FLL, Fort Lauderdale | Receiving warehouse, the customers' mailbox, storage, customer drop-off, cashier |
| CAY, Les Cayes | Hub (gateway), customs cleared here, pickup point |
| JER, Jérémie | Pickup point run by a partner, served through Les Cayes |
| MIR, Miragoâne | Pickup point and home delivery, served through Les Cayes |
| CAP, Cap-Haïtien and GON, Gonaïves | A second hub and its town, there only to show that a Gonaïves parcel is refused in a Les Cayes bundle |
| Services | Air standard, air express, ocean consolidated |
| Prices | Weight bands per destination (flat 0 to 10 lb, flat 11 to 20 lb, then per lb), an extra fee per phone, one insurance product, a storage fee, shipping supplies (boxes, tape) |
| Settings | English; collect allowed; credit accounts allowed; cash, card, Zelle and bank transfer at the cashier; employee discounts on |

Before the first load, in Control:
- the company is on the Business plan. An area whose module a plan lacks is left out, and the result names it;
- give it enough licences for the trainees, and approve their devices as usual.

## 4. What the trainees find: every area has data

No menu item opens on an empty page. Each line below names the area as the menu does.

**Front office**

| Area | Situations |
|---|---|
| Customer drop-off (FLL) | A customer in good standing with an open shipment to add parcels to; a customer with a credit account; a suspended customer who cannot get a new shipment; an accepted quote waiting to be turned into a shipment |
| Cashier, and payments to verify | Unpaid invoices; a Zelle payment and a bank transfer waiting for finance to confirm them; an invoice to pay with two methods; the day's drawer with takings |
| Invoices, credits to approve | Four weeks of invoices: paid, unpaid, collect, on account and credited; a credit note and a void waiting for approval |
| Customers | About 25 customers: active, suspended and banned, with and without a credit account, French and English |
| Credit accounts | Two accounts, one within its limit and one over it, with a statement |
| Quotes | Quotes that are open, accepted, turned into a shipment and expired |
| Supplies, supplies stock | A catalogue of boxes and tape; sales at the counter and a stand-alone order; one item low on stock |
| Pickup counter (CAY, JER) | Paid parcels ready; a collect shipment to pay before release; a parcel collected by the person the customer named |
| Support | A support agent's look-up: a caller's phone number, then the tracking number of one shipment |
| Tickets | Open, answered and closed tickets, one opened by a support agent for staff to act on |

**Warehouse**

| Area | Situations |
|---|---|
| Warehouse reception (FLL) | Packages expected today; an overdue pre-alert; a package with no pre-alert |
| Inspection, its queue and set-up | A queue with packages to check; one held for a compliance check; the check rules |
| Holds | Packages on payment, inspection and customs holds |
| Items to review, item catalogue | Declared items waiting for review (a phone carrying the extra fee); the catalogue |
| Parcels, inventory on hand | Parcels at every stage; shelves with parcels old enough to owe a storage fee; a stock count in progress |
| Bundles | An open bundle per town being filled; a closed one; a Les Cayes hub bundle carrying the Jérémie and Miragoâne bundles and loose parcels; a Gonaïves parcel to try in the Les Cayes hub bundle (refused) |
| Dispatches, carriers | One dispatch on the way with its manifest; one landed at Les Cayes; three carriers with their schedules |
| Arrivals (CAY) | The landed dispatch waiting for its arrival scan; parcels held for customs; parcels cleared |
| To forward (CAY) | A bundle for Jérémie and loose parcels to send on |
| Delivery, drive (MIR) | Today's run: a stop delivered, a stop failed (nobody home) and kept for pickup, a stop still to do on the driver's screen |
| Shipments, events | Every shipment's history, with public and internal events |

**Back office**

| Area | Situations |
|---|---|
| Company shipments | A router for Les Cayes waiting for someone to approve it as company use; one already cleared |
| Employee discounts | Two levels; a fictional staff member with a level, a discounted invoice and one that reached the month's cap |
| Insurance | The company's policies, an insured shipment with its certificate, a damage claim being handled and one paid |
| Bills, profit | Carrier bills for the dispatches; the profit of each shipment |
| Reports | Four weeks of sales, receivables, volumes, bundles, company shipments and employee discounts |
| Activity, audit | The history of who did what, signed by the fictional staff |

**Settings and the company**

Locations, services, charges, roles, staff and every settings page show the training company's real set-up: what each area above uses. The public site and the customer portal carry the company's brand. With the three portal customers, trainees see the same story from the customer's side.

Partner-run destination: Jérémie is run by a partner, *Jérémie Express Partners*, so trainees see what a partner's agent sees and does not see.

## 5. The trainer's sheet

A one-page who's-who, delivered with the build as a project doc (en, fr, es). It lists each fictional customer's phone number and what to practise with them. For example:
- *+1 305 555 0104, Ana Pierre: two invoices to pay at the cashier*;
- *+1 305 555 0117, Marc Dubois: a collect shipment ready at Jérémie*.

## 6. Reset

- **Kept.** The company itself, the trainees' staff accounts, roles and role assignments (trainees keep their sign-ins), and its brand and public site. The fictional staff are put back as they were. The branches and warehouses are kept as records, because staff rights point to them, and their settings are put back to the training values.
- **Cleared, then loaded again.** Everything else the company owns in Operations:
  - customers, packages, shipments and parcels, invoices and payments;
  - bundles, dispatches and tracking events;
  - tickets, claims and quotes;
  - prices, services, insurance, supplies and the activity history;
  - the customer accounts trainees made.
- **One company only.** The reset deletes only rows of that company, in the order the tables depend on each other, inside one transaction: it finishes completely or changes nothing.
- **Nothing forgotten.** A test lists every table that has a company column and fails the build when a new table is in neither the *cleared* nor the *kept* list. A future feature cannot leave training data behind.
- **Control side untouched.** Plan, subscription, invoices and licences stay. Training shipments do count toward the company's monthly cap, which only matters on staging.

## 7. What gets built

1. **Control.** The *training* field on the company answer Operations already reads (added, nothing changed).
2. **Operations.** The *Training data* page (staging only); the loader, extending the existing development demo day from the warehouse to the whole chain; the reset; the portal passwords shown once.
3. **Tests.** Load on an empty company and open every menu area: none may be empty (section 4). Reset, then check the company is back to the start and another company is untouched. The table-coverage test. A check that Production registers none of it.
4. **Docs.** The trainer's sheet (section 5), release notes, a help article for the administrator.

No database change and no SQL to run. Deploy the usual way, tag `hdl` as `training` in Control, then load from Operations.

## 8. Owner answers (2026-11-06)

- The company is on Business.
- The fictional staff, with an employee discount: yes.
- English, for the company and its customers.
- The administrator resets at the end of each training; no daily limit.

## 9. As built (2026-11-06)

- **Dates (T-9):** staging's clock can show another day to the loader only (its own async flow); every use case, event, invoice, drawer and report gets that day's date. Signed calls to Control always use the real time.
- **The page is mapped everywhere** so help knows its address, but only staging registers the desk: anywhere else it answers "not found". The help article shows only where the page does (a new help condition).
- **Who:** the company's administrators: company-wide *settings edit* and *role permissions* rights.
- **Fictional staff:** every one has a second factor with a random secret and a random password nobody is told. Sensitive settings ask for a fresh second factor, so the loader opens a session for them as a sign-in would. The Zelle and bank details are written directly (the payee needs a fresh code by a real person); no Zelle picture.
- **Sandra** (shipping) also gets a company role *Company shipments* to send them; Claire approves.
- **Volume:** 25 customers and about 50 shipments; the loader takes under a minute here.
- **Claims:** not in Operations yet, so none are loaded. **Support agent tickets:** the ticket desk takes tickets from customers only, so the open tickets are customers'.
- **Text messages:** no text provider is set for the company; the phone numbers are fictional anyway.
- **Reset:** the tables come from the database model; each is cleared, kept or shared, and a test fails when a new table is none of them. Files already saved (parcel photos, ticket proofs) stay on disk; they are a few kilobytes each.
- **Control:** the company answer Operations already reads gains *training*, read from the company's tags (no extra query). Platform API must be deployed with Operations.
