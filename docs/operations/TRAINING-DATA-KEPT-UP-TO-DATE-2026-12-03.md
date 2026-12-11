# Training data kept up to date - design note (2026-12-03)

| | |
|---|---|
| Plane | Operations (staging only, as before) |
| Status | **Agreed with the owner, 2026-12-03; built 2026-12-03** (4.0.323, release notes §130; see section 8) |
| Builds on | Training data for staging (2026-11-06, package 240) |
| Database | No change, no SQL |

## 1. Why

The training company (Harbour Demo Logistics, `hdl`) was built so that "no area is without data, so everybody has something to train on" (owner, 2026-11-06). Since then, door pickup, credit account payments, customer terms, the staff notice and partner agreement, versioned Zelle terms, waybill conditions, data requests and keeping data were added. The loader knows none of them, so trainees open those pages on an empty screen. Claims, credit contracts, company shipments and employee discounts were added to the story along the way and are fine.

Today nothing stops this from happening again:
- **Reset is guarded:** a test fails when a new table is neither cleared nor kept.
- **Loading is not:** the test checks a hand-written list of about 30 addresses, mostly that each page opens (status 200). A new menu item is not on the list, and an empty page passes.

## 2. The rule (built into the tests)

1. **The list of areas comes from the menu itself.** The test signs in as the company Owner after a load, reads every staff link of the menu (`OperationsNavigation`, about 70 today) and opens each one.
2. **Every area must show records, not its empty message.** Each page that lists things already has an empty-state sentence ("No …yet"). The test fails when an area shows it.
3. **Exceptions are named, with a reason.** A short list in the test, for example:
   - `/staff/settings/api`: no API keys on a training company (T-6);
   - `/staff/settings/email`: the company sends through Vixly's server on staging;
   - `/staff/help`, settings pages that are forms, not lists.

   Adding a menu item therefore fails the build until someone loads data for it or adds it to the exceptions with a reason.
4. **The portal too.** The same check for the customer portal's menu, signed in as the three portal customers.

## 3. The routine for every feature package

Like the release notes and the UI inventory rows, every package that adds or changes a screen comes with:
- **its training scenes:** a few situations in the story, done through the real use cases by the fictional person whose job it is (T-1, T-7);
- **a line on the trainer's sheet** (en, fr, es): which customer or staff member, and what to practise;
- **the release notes say so:** "Training data: …" or "Training data: none needed, because …".

## 4. Catching up: the scenes to add now

| Area (menu) | Scenes | Who signs it |
|---|---|---|
| Door pickup: Pickups, Settings → Door pickup | Door pickup on, a Fort Lauderdale area (see section 8). Cash at the door on. Today: a pickup route with one picked up and paid at the door, one picked up but not paid at the door (the fee goes on the shipment's invoice), one missed and one still to do; a request waiting for a date; one received at the warehouse and billed | Hub manager, driver; customers on the portal |
| Credit accounts: account payments, statements | Harold pays part of his statement at the counter; Lucie's statement shows the month and her payment; one payment by Zelle waiting to be verified | Cashier, finance |
| Terms and privacy (Settings → Terms) | The customer terms and privacy notice started from the templates, open points filled, published (version 1); a draft version 2 with a change waiting. Acceptances: the portal customers online (see section 8) | Administrator; customers; clerk |
| Staff notice and partner agreement (Legal → Staff documents) | Both published. The fictional staff have read the notice; Natacha (support agent) and the Jérémie partner agent have accepted the agreement | Administrator; fictional staff |
| Zelle terms | Version 1 published; version 2 published two weeks ago, so payments before and after show different versions | Administrator, cashier |
| Waybill conditions | Air and ground conditions published; the dispatches' waybills print them | Administrator |
| Data requests (Legal → Data requests) | One answered (Ana asked for her data: exported, closed); one open, due in a few days (a former customer asks to be forgotten, still owing a small invoice so the trainee sees the refusal and its reason) | Customer service |
| Keeping data (Legal → Keeping data) | Periods set: closed accounts 24 months, photos 12, conversations 24, text log 6; the last clean-up run listed | Administrator |
| Legal settings | Answer period 30 days; privacy notice required before sign-up (on) | Administrator |
| Home delivery (Delivery, Drive, Settings → Delivery) | Already: today's Miragoâne run (one delivered, one failed, one to do). Added: cash on delivery on, two tries, proof by signature and photo; four past runs over the four weeks, settled with their cash paid in; a parcel failed twice and returned to the pickup counter; a delivery fee billed on its own invoice; tomorrow's run planned and not started; one run cancelled with its reason | Hub manager, driver, cashier |
| Routes (route map, run sheet, driver's screen) | Today's runs (delivery at Miragoâne, pickup at Les Cayes) have driver positions so the map shows where the driver has been; the run sheet prints; on the driver's screen, the stops still to do | Driver |
| Events (Events, Settings → Events) | Event settings saved (emails on, two causes switched off); on shipments: a public delay event ("Flight delayed by weather"), an internal note, a customs event with its cause, and one event voided with its reason, so the timeline shows each kind | Hub, ship manager |
| Company shipments, employee discounts, claims | Already in the story; the check in section 2 confirms them | |

Any other area the new menu test (section 2) finds empty gets its scenes in the same package, or an exception with its reason.

The trainer's sheet gains a section per row above (en, fr, es).

## 5. Reset

No change to the rule: the new rows (door pickups, statements, terms and their acceptances, staff documents, data requests, retention runs) belong to the company and are already in the cleared list, as the table-coverage test requires. The trainees' own acceptances of the staff notice are cleared too, so each new group reads it once (see question 1).

## 6. Owner answers (2026-12-03)

1. **Staff notice:** published. Each real trainee reads it once per load or reset; the Owner is exempt.
2. **Privacy notice:** published, so trainees can sign up as customers of their own.
3. **Door pickup fee:** both. The driver collects cash at the door (setting on), and one stop is recorded as not paid at the door, so its fee goes on the shipment's invoice.
4. **More scenes (owner, 2026-12-03):** complete what was already thin, such as events, home delivery and routes (rows added to section 4).
5. **The rule:** yes. A new menu item fails the build until it has training data or a named reason.

## 7. What gets built (one package)

1. The new scenes in `OperationsTrainingStory` and `OperationsTrainingSteps`, through the real use cases.
2. The menu-driven test (staff and portal) with its exception list; the old hand-written list goes.
3. The trainer's sheet updated (en, fr, es); release notes; UI inventory rows if a screen changes (none expected).

## 8. As built (4.0.323)

- **The rule:** `OperationsTrainingCoverage` (tests) reads the Owner's staff menu after a load, opens each area (at each warehouse when the page is per warehouse) and fails on the area's own empty sentence (English resource texts whose key ends in `.none`, `.empty` or `.nothing`). Exceptions with reasons: help pages, Training data, API keys, the company's mail server, **Drive** (routes belong to the fictional drivers). Sentences allowed on one area: the site's "no unpublished change" line, and card readers on Payment settings (a training company has no Stripe account). `VIXLY_TRAINING_REPORT=<file>` writes what each area shows instead of failing.
- **The portal menu is not checked by this test:** the portal is the Customer plane, tested on its own. The three portal customers have a full history as before.
- **What the first run found empty:** Terms and privacy, Staff and partners, Data requests, Door pickups, the document logo, the country contacts, the inspection list, and the ocean waybill conditions. All filled.
- **Changes from the design:**
  - The door pickup area is at **Fort Lauderdale** (pickups bring goods to the origin warehouse), covering postal codes 330, 331 and 333 **every day**, so a load on any day has today's round. A second driver, Jean-Robert Saint-Fleur, runs it.
  - **Terms acceptances are online only** (customers accept on the portal only, owner 2026-11-26): the three portal customers accept. No counter or paper acceptance.
  - Retention periods: closed accounts 24 months, photos 12, conversations 24, text log 6.
  - The partner's agent Rony Jean-Louis (Jérémie Express Partners) is added, so the agreement has a partner who accepted it.
  - The training company's texts are English only; the French and Spanish starting texts are cleared before publishing.
  - The load passes the administrator's site address so the starting texts name the website, as the Terms page does.
- **Files:** `Hosting/Training/OperationsTrainingLegal.cs` (new), `OperationsTrainingStory.cs`, `OperationsTrainingSetup.cs`, `OperationsTrainingSteps.cs` (partner agent, website), `OperationsTrainingDesk.cs`, `OperationsTrainingEndpoints.cs`; test `Training/OperationsTrainingCoverage.cs` (new).
