# Release 2026-10-25: first production fixes

| | |
|---|---|
| Packages | 150, 151, 152 |
| Tested | Full test run 151 on the development copy: every suite green (architecture rules included); to check on staging before production |
| First install or update | Update (see docs/global/PRODUCTION-UPDATE-RUNBOOK.md) |

## 1. What changed (for the owner)
- **Control staff employee numbers:** every Control staff member gets `TC-0001`, `TC-0002` … automatically when invited. The field is gone from the invite form. Existing staff are numbered in the order they were invited (the update replaces any number typed by hand).
- **Public payment page:** while the first invoice is being prepared, the page now checks every 10 seconds for 5 minutes (it was every 3 seconds without end), then shows a "Check again" button. When Platform asks a visitor to slow down, the page says "Too many attempts" instead of "We cannot reach our service".
- **Platform API limits:** the sign-up status and the sign-up invoice each allow 300 requests an hour per visitor (status was 60, shared with the invoice). Found on production: the payment page used the whole hour in a few minutes.
- **Offer page (sign-up with an offer link):** the offer card has padding, the expiry date has its own line and no longer wraps, the email line is set apart, and the Accept button is no longer inside an empty panel.
- **Designed emails (package 151):** every email now comes with a designed version, and the plain text stays for mail programs that want it.
  - **Vixly's own emails** (Control invitations, sign-up, billing, terms, licences): the Vixly logo on a blue header, the main link as a button ("Choose my password", "Confirm my email", "Pay online" …), the link again below it to copy, and a footer with the support address and Tech Crafters' address.
  - **Company emails** (Galeo to its customers and staff): the company's name as the header, the same button and copy link, and "This email was sent by Galeo Logistics." They never show Vixly; a test checks it in all three languages.
  - The texts themselves did not change; each email's button has its own words in English, French and Spanish.
- **Company profile without approval (package 152):** on Settings → Company, the owner now saves the trading name, email, phone and address directly. Only the **legal name** still goes through a request with proof that Control approves; approving it changes the legal name only and keeps the rest of the profile as the company last saved it. Control's company page says so.
- **Phone numbers in international form (package 152):** Control, the company workspace, the customer portal and the payment page show every phone as `+1 855-548-0504`, `+509 4137-6609`, `+33 6 12 34 56 78` … What is saved does not change; call links keep the saved number.
- **Country flags (package 152):** the website's locations and the Locations pages show real flag pictures (Windows shows flag emoji as two letters, "HT").
- **Logos (package 152):** when a company uploads a logo, the blank margins around it are cut away first, so it fills the header. Logos already uploaded need uploading again once.
- **Operations roles page:** 14 permission groups showed raw keys (`ui.permissions.area.charges` …); they now read Prices, Quotes, Shipments, Counter … in English, French and Spanish. A new test fails the build if a permission or group has no text.

## 2. Database
- **Run** `build/scripts/sql/vixly-v4-database.sql` **before** copying files.
- **New migrations:** Platform `EmployeeNumbers` (a sequence, the backfill of existing staff, a unique index on the employee number).
- **Migrations after the script:** Platform 24, Operations 56, Customer 1.
- **Removes nothing:** the previous version runs on the new database (rollback is safe; it simply does not use the sequence).

## 3. Settings
No setting changes.

## 4. Order and checks
1. Back up the database, and keep the previous publish folders.
2. Run the SQL script (same file for staging and production).
3. Copy, behind `app_offline.htm`: Platform API, Control (Platform Web), Operations API, Operations Web, Public. The customer portal does not change.
4. Check `/health/ready` on each, then:
   - Control → Users: each person shows an employee number (`TC-0001` for the first SuperUser);
   - invite a test person: the invite form has no employee number field, and the person gets the next number;
   - galeo.vixly.ltd → Roles → Add a role: every group heading reads as words;
   - vixly.ltd → open an offer link: the offer card and the Accept button look right on a phone and a computer;
   - Control → invite yourself on a second address (or "Forgot your password?"): the email shows the Vixly header and a button;
   - galeo.vixly.ltd/customer → "Forgot your password?": the email shows Galeo Logistics, a button, and no Vixly;
   - galeo.vixly.ltd → Settings → Company: change the phone and save (no approval asked); the legal name form asks for a reason and proof only;
   - Control → the company's page: the phone reads `+1 …`;
   - galeo.vixly.ltd → Website: upload the logo again, publish, and check the header; the locations show flags.

## 5. Known limits and follow-ups
- The payment page text "We are preparing your invoice" waits for Platform's outbox; if the invoice never comes (for example the billing Company profile is missing), the page stops after 5 minutes and the visitor can come back later.
- French and Spanish texts added here are marked `needs-review`.
- Company emails use the company name as the header; showing the company's own logo and colour (from Website settings) is a follow-up.

## 6. Second update of the day: health details, waived settings, logo
No database change: copy the files only (all six sites use the shared health code).

- **Why a site is Degraded or Unhealthy:** `/health/ready` still answers one word to everyone. With `?key=` (or the `X-Vixly-Health-Key` header) and the site's `VixlyHealth__DetailKey` (32 characters or more), it lists each check, its status and what is wrong: the setting's name and environment name, or the error message. Values are never shown.
- **Settings left out on purpose:** `VixlySettingsCheck__Waived__0`, `__1`, … name optional settings the site runs without (for example `PlatformPayments:Stripe:SecretKey`). They no longer degrade the site and are listed as "waived on purpose". Required settings cannot be waived.
- **Website logo:** the header logo is larger (56 px, 44 px on a phone), and the footer shows the logo: the dark-background logo when one is uploaded, otherwise the main logo on a white plate.

**Settings to add (each site):** `VixlyHealth__DetailKey` (new secret, environment variable). Optional: `VixlySettingsCheck__Waived__n`.

**Checks:** open `/health/ready?key=…` on api.vixly.ltd and Control; the Degraded line names the missing setting. galeo.vixly.ltd: the logo shows in the header and the footer.

## 7. Third update: idle warning in Control, countdowns, locations side by side
No database or setting change. Copy Control (Platform Web) and Operations Web.

- **Control:** one minute before the 5-minute idle sign-out, a box says so, with a countdown and "Stay signed in". At zero the page signs out on its own and the sign-in page says why. Several open tabs share the clock. Activity sent at most once a minute, as before.
- **Operations:** the existing warning (2 minutes before the 15-minute sign-out) now shows the countdown too.
- **Website locations:** countries sit side by side, each with its locations below; one country alone keeps its cards in a row.
- The countdown only displays what the server already enforces; the server still ends the session on its own.

**Checks:** sign in to Control and leave it for 4 minutes: the box shows 1:00 counting down; "Stay signed in" closes it; leaving it to zero lands on the sign-in page with the reason. galeo.vixly.ltd/staff: the same after 13 minutes, from 2:00. galeo.vixly.ltd: Haiti and United States side by side.

## 8. Fourth update: company emails in the company's look
No database or setting change. Copy Operations API and Operations Web (and Control, which shares the email layout).

- Emails a company sends (customers and staff) use its **published** website logo, on white under a band of its main colour, and the button in that colour.
- PNG or JPEG logos up to 300 KB; a WebP or larger logo, or no published logo, keeps the plain header with the company name.
- A main colour too light for white text keeps the plain colours. Still never "Vixly".

**Check:** galeo.vixly.ltd/customer → "Forgot your password?": the email shows the Galeo logo and colour.

## 9. Fifth update (2026-10-26): customer home address, shorter package forms
**Database: yes.** Run `build/scripts/sql/vixly-v4-database.sql` first (new Operations migration `CustomerHomeAddress`: six empty `Home_*` columns and `HomeAddressUtc` on `ops.Customers`; nothing removed, so the previous version still runs on it). Then copy Operations API, Operations Web and the customer portal.

- **Home address:** after signing in, a customer with no address is asked for it once (street, more, city, region, postal code, country); street, city and country are required. They change it later on Profile. Staff see it on the customer's page.
- **V3 customers:** the migration tool copies their V3 address onto V4 customers that have none, matched by email, never overwriting:
  1. Dry run: `dotnet run --project build/tools/V3Migration -- --tenant 01A17160-EE7F-765E-9647-DA058D9E8677 --addresses-only`
  2. Read the report (`v3-migration-<time>.txt`): each customer copied, skipped (no V3 address) or a problem (unreadable country).
  3. Same command with `--apply`.
  Customers left without an address are asked at their next sign-in.
- **Announce a package:** no Store field.
- **New shipment:** no "A new package in it" section; packages are announced on their own page.

**Checks:** sign in as a test customer with no address: the address page shows; save it; the home page opens. Profile shows the address. Staff → the customer's page shows it.

## 10. Sixth update (2026-10-26): payments added one by one, the card last for the rest
**Database: yes.** Run `build/scripts/sql/vixly-v4-database.sql` first (new Operations migration `SplitCardPayments`: `OtherTenders` and `ZelleTermsAccepted` on `ops.CardCharges`; nothing removed). Then copy Operations Web (and Operations API, which shares the application code).

- **Cashier → Pay:** one row, *Add a payment* (method, amount, cash handed over or reference). Each added payment goes into the list and comes off *Left to pay*; the row offers what is left for the next one. Any line can be removed. *Take the payment* records them all as one payment with one receipt, once nothing is left (the last one may stay in the row without *Add*). Cash once per payment; the Zelle box shows only when Zelle is used.
- **Card, always last:** *Charge the rest by card* (payment page or a reader) charges only what is left. The lines added before it wait on the card charge and are recorded with the card, as one payment, when Stripe approves it; declined or abandoned, nothing is recorded. The page says to keep the customer's cash until then.
- **One card per invoice** (on the page): two different cards cannot be used on the same invoice.
- **Zelle with a card:** the card part is paid at once; the Zelle part waits for finance as before. *Not received* takes back only the Zelle part.
- Up to six lines per payment (was three).

**Checks:** an invoice: add cash 1.00 (handed over 5.00), then *Charge the rest by card* on the page; the card page says "Plus 1.00 … recorded when the card is approved"; pay with a test card; the payment shows Cash 1.00 (change 4.00) and Card for the rest, and the drawer has the 1.00. Another invoice: cash, then MonCash for the rest, *Take the payment*.

## 11. Seventh update (2026-10-27): freight collect at the cashier and the counter; no "New shipment" on the customer page
No database or setting change. Copy Operations Web and Operations API.

- **Cashier → an invoice:** a box *Where the customer pays*: *Pay at the destination* (with an optional reason), or *Pay here instead* to undo. Any person who takes payments, when the company allows freight collect (Settings). The invoice and its shipment switch together; the amounts don't change.
  - Only on a shipment's invoice with nothing paid, waiting for confirmation or on account; never with supplies; back to *paid here* only until a parcel has left.
  - After a switch the page says to reprint the waybill. Recorded in the audit with who, when and the reason.
- **Counter → an open shipment:** the same box, for people who take payments, while the shipment is still open.
- **The sender can still pay anytime on the portal**, collect or not.
- **Customers → a customer:** the *+ New shipment* button is gone; shipments are made at the counter by the people allowed to.
- **Portal → Announce a package:** the store field is back, named *Purchase store* (the shop the customer bought from), with examples; also copy the customer portal.

**Checks:** allow freight collect in Settings; open an unpaid shipment invoice at the cashier; *Pay at the destination*; the invoice says freight collect and the shipment can be bundled unpaid; *Pay here instead* puts it back. A customer's page has no *New shipment* button.

## 12. Eighth update (2026-10-27): ID labels scanned at the inspection station; a better phone camera
No database or setting change. Copy Operations Web and Operations API.

- **Parcels moved from V3 are found by scan again.** Their numbers keep V3's dashes, and the barcode on their ID label holds them; the scan was cleaned to letters and digits before the search, so it never matched. The search now tries the exact number, then the number without dashes, spaces, slashes, dots or underscores. This fixes the inspection queue, the station pages (move, shelf count, repack, bundle) and arrivals. Parcels made in V4 were not affected.
- **A clearer message:** a parcel that is found but has no inspection waiting (already finished, or let go at the station) now says so, instead of "This inspection was not found."
- **Phone camera, on the station pages and the dock scan (one shared reader):**
  - asks the back camera for full HD (it was the browser's default, often 640×480, too small for an ID label) and continuous focus where the phone allows it;
  - asks the phone's own reader only for the barcode types it supports (an unsupported type made it fail silently), otherwise the bundled reader with "try harder";
  - checks about six times a second;
  - a *Light* button when the phone has a torch;
  - a message when the camera cannot open (permission refused, or a browser that cannot read barcodes), instead of nothing.

**Checks:** on a phone, *Inspection → queue*: *Camera*, point at a migrated parcel's ID label (a number with dashes) that is waiting for inspection; its inspection opens. Scan a parcel that is not waiting: the page says it was found but is not waiting. Deny the camera permission: a message says to allow it. Phones need the page on https.

## 13. Ninth update (2026-10-27): inactivity sign-out set by the security administrator
**Database: yes.** Run `build/scripts/sql/vixly-v4-database.sql` first. It adds two migrations, both named `IdleSettings`, and removes nothing:
- Operations: `StaffIdleMinutes`, `CustomerIdleMinutes` and `IdleWarnMinutes` on `ops.TenantSettings` (15, 60 and 2 for existing companies);
- Control: `IdleMinutes` and `IdleWarnMinutes` on `platform.SecuritySettings` (5 and 1).

Every company keeps the times it had until someone changes them. Then copy Operations Web, Operations API, the customer portal and Control.

- **Operations → Settings → Security → Sign-out after inactivity:**
  - **Staff:** 5 to 60 minutes, 15 by default.
  - **Customers on the portal:** 15 to 240 minutes, 60 by default.
  - **Warn before:** 1 to 5 minutes, 2 by default.
  - The same people who change *Require MFA* change these, with a fresh confirmation. The change is recorded in the history.
- **Customer portal:** customers now get the same warning with a countdown and *Stay signed in*. After the sign-out, the sign-in page says why.
- **Control → Users → Sign-in security:** the security administrator (the right to end sessions) sets *Sign out after* (5 to 30 minutes, 5 by default) and *Warn before* (1 to 5, 1 by default), with a fresh confirmation. The change is recorded in the history.
- **When a change applies:** at once on the server where it was made. Elsewhere it applies within a minute, from each person's next page. The server enforces the time; the page only warns.
- The activity lists (staff sign-ins in Operations, sessions in Control) use the set time to show when an unattended session ended.

**Checks:**
1. In Operations Settings, set staff to 20, customers to 90 and warn to 3, then save.
2. Open any staff page. The page source has `data-idle-warn="1020" data-idle-end="1200"`.
3. On the portal, sign in as a test customer. The page has `data-idle-end="5400"` (it can take up to two minutes to show).
4. In Control → Users, set 10 and 2 minutes. Stay idle: the warning shows at 8 minutes and the sign-out comes at 10.

## 14. Tenth update (2026-10-27): customers pay on the portal by Zelle, bank transfer or card
**Database: yes.** Run `build/scripts/sql/vixly-v4-database.sql` first. It adds the Operations migration `PortalPayments`, which puts six columns on `ops.TenantSettings` and removes nothing:
- `PortalZelle`, `PortalBankTransfer`, `PortalCard`;
- `BankTransferInstructionsEn`, `BankTransferInstructionsFr`, `BankTransferInstructionsEs`.

Companies that took cards keep them on the portal. Then copy Operations Web, Operations API and the customer portal.

- **Settings → Payment methods → Offer on the customer portal:** one box each for Zelle, bank transfer and card. A method shows on the portal only when its box is ticked and it is set up:
  - **Zelle:** accepted, with its tag or email/phone, the name shown and the terms;
  - **Bank transfer:** accepted, with its instructions (English required; French and Spanish optional);
  - **Card:** accepted, with the Stripe account connected.

  Cash, cheque and the company's own methods (MonCash…) are never offered there. Changing the bank instructions needs a fresh confirmation, like Zelle's payee.
- **Portal → Invoices:** an unpaid invoice gets a **Pay** button when at least one method is offered. With several, the customer chooses; with one, it opens directly (card alone goes straight to Stripe's page). The customer always pays the whole amount left.
- **Zelle:** the QR picture, tag, email or phone, name, the amount and the invoice number to write in the memo. The customer accepts the terms, gives the Zelle confirmation number and presses *I have sent the payment*.
- **Bank transfer:** the company's instructions, the amount and the invoice number. The customer gives the transfer reference.
- **After sending:** the invoice shows *waiting for confirmation*. The payment appears in **Payments to verify**, marked *Sent by the customer on the portal*. Finance marks it received or not received, as for the cashier's Zelle. Sending twice records one payment.
- A customer can never see or pay another customer's invoice.

**Checks:**
1. In Payment methods, accept Zelle (tag, name, terms) and bank transfer, write the instructions, tick both portal boxes and save (with a fresh confirmation).
2. On the portal, as a test customer with an unpaid invoice, press **Pay**, choose Zelle, accept the terms, enter a reference and send. The invoice shows waiting for confirmation.
3. In Payments to verify, the payment is marked as sent by the customer. Mark it received: the invoice is paid.

## 15. Eleventh update (2026-10-27): all the labels of a shipment at once
**Database: not for this change.** The global script `build/scripts/sql/vixly-v4-database.sql` is regenerated and now also carries the portal team's Operations migration `CustomerWelcomeTour`; run it before copying their customer portal and Operations API. For this change, copy Operations Web.

- **Counter shipment page and staff shipment page:** a new bar, *Labels of this shipment*:
  - **Print all ID labels (3):** one PDF in a new tab, one label per page, ready to print in one go;
  - **Print all shipping labels (3):** the parcels cleared for shipping, one per page; each is then marked printed. Staff who don't see the warehouse's parcels don't get this button;
  - **Send all to printer:** shown when the origin warehouse has a label printer for that kind of label (ID or shipping). All the labels go to it at once. Shipping labels still waiting for inspection or a hold are left out, and the message says how many.
- **One label:** each parcel line keeps its own *ID label* link, and on the staff shipment page a *Shipping label* button when the parcel is cleared, to reprint just that one.
- **Unchanged:** warehouse reception (one ID label per parcel as it arrives), the inspection station and *Labels to print*.

**Checks:**
1. At the counter, create a shipment with 3 parcels. Press **Print all ID labels (3)**: one PDF with 3 pages opens.
2. On the shipment, press **Print all shipping labels**: the cleared parcels print, one per page, and show *Printed*.
3. With a label printer in the warehouse, choose it and press **Send all to printer**: the message says how many labels were sent.

**Also fixed in this update (portal team's work merged on 2026-10-27):**
- **Insurance → Add a policy** showed "Something went wrong": the new tabbed page read the policy's name before there was a policy. It opens again.
- The `CustomerWelcomeTour` migration now runs inside the global SQL script, which stopped with "Invalid column name 'WelcomeTourDismissedUtc'". The script was run twice on an empty database without errors.

## 16. Twelfth update (2026-10-28): tracking numbers, the document logo, quote PDFs
**Database: yes.** Run `build/scripts/sql/vixly-v4-database.sql` first. It adds the Operations migration `TrackingAndDocumentLogo` and removes nothing:
- on `ops.Shipments`: `TrackingNumber` (unique) and `TrackingNumberUtc`;
- on `ops.TenantSettings`: `TrackingPrefix` (default VX), `DocumentLogoImageId`, `LabelLogoImageId`, `DocumentLogoUtc` and `DocumentLogoByUserId`.

Then copy Operations Web, Operations API, the customer portal and Control (Platform Web).

**Tracking numbers**
- **Format:** `VX 482 917 36 054`, two letters and 11 digits. The digits are random, never in sequence, and the last one is a check digit, so a mistyped number is refused instead of showing another shipment.
- **When a shipment gets one:** when its invoice is paid in full, charged to the customer's credit account, or the shipment is collect. A Zelle or bank transfer waiting for finance gets none until finance marks it received.
- **Where it shows:**
  - the counter and staff shipment pages ("Given once the shipment is paid" until then);
  - the customer portal's shipment page, with a *Track* link;
  - the invoice and receipt PDFs;
  - the customer's emails about the shipment (ready for pickup, out for delivery, delays);
  - the shipping label, as its main barcode.
- **Shipments already paid, on account or collect** get their number when Operations Web starts after the update (the hourly clean-up round), and any missed later.
- **Tracking on the company website** (`/en/track`) now works with the tracking number. It shows only the steps and their dates, never names, addresses or amounts.
- **Settings → Numbering → Tracking numbers (2 letters):** VX by default. A white-label company can use its own letters. Numbers already given keep theirs.

**Document logo (Company page)**
- **Company → Document logo:** upload a PNG (at most 1 MB and 2000 × 2000 pixels; Owner and Administrators, with a fresh confirmation). Once saved, the page shows:
  - the logo as it prints, and its black and white copy for labels;
  - its size, and who saved it when;
  - *Sample page (PDF)* and *Sample shipping label (PDF)*.

  *Replace logo* and *Remove logo* are there too.
- **It prints at the top of** invoices, receipts, statements, the declaration, the insurance certificate, the packing list and commercial invoice, house waybills, manifests, the shipper's letter, the run sheet and quotes. Shipping labels print the black and white copy. Without a logo, the company name prints as before.
- **Control → Billing settings → Company profile:** the saved logo is now shown, with *Replace the logo* and *Remove the logo*. The logo section always shows; before the profile is saved it says to save the profile first.

**Quote PDF**
- **Quotes and Quotes → all quotes:** each quote has *Print (PDF)*, and *Email to customer* while it is open. The PDF is in the customer's language, with the logo, the route, the pieces, the priced lines, the total and *Valid until*. The email goes to the customer's address with the PDF attached. A withdrawn or past quote is not emailed.
- *Valid until* is the quote's own number of days, 14 by default, set on the quote form as before.

**Also in this update**
- The global SQL script carries the portal team's `CustomerWelcomeTour` migration (section 15).

**Checks:**
1. Take a payment for a shipment at the cashier: the counter page shows its tracking number; the receipt PDF prints it.
2. On the company website, open Track and type the number with spaces or small letters: the steps show. Change one digit: "No shipment matches this number".
3. Company → Document logo: upload a PNG; the page shows it with its label copy; open both samples.
4. Print a shipping label: the logo is at the top and the tracking number is the large barcode.
5. Quotes: open *Print (PDF)* on a quote, then *Email to customer*; the customer receives the PDF.
6. Control → Billing settings: the logo shows under Company profile.

## 17. Thirteenth update (2026-10-28): shipping labels only after payment
**Database: no.** Copy Operations Web.

- **A shipping label now prints only once the shipment has its tracking number**, that is when it is paid, charged to a customer account or marked collect. A shipment waiting for payment (including a Zelle or bank transfer not yet confirmed) gets no shipping label, so it cannot be labelled and moved on by mistake.
- **Counter and staff shipment pages:** until then, the *Labels of this shipment* bar shows only the ID labels, with the line *Shipping labels print once the shipment is paid.*. Each parcel line says *After payment* instead of the *Shipping label* button.
- **Inspection station:** unchanged. Parcels are still inspected when they arrive, paid or not. A checked parcel of an unpaid shipment prints no shipping label; its label prints after payment, from the shipment or from *Labels to print*.
- **Labels to print** lists only shipments that have their tracking number.
- **Label printers (ZPL):** the shipping label sent to a thermal printer now carries the company's black and white logo (from Company → Document logo) and the tracking number as the large barcode, with the number written under it. Without a logo, the company name prints as before.
- A link or button used before payment answers *Not paid yet: the shipping label prints once the shipment is paid, charged to an account or collect.*

**Checks:**
1. At the counter, create a shipment and don't take payment: the bar shows only the ID labels and the payment line.
2. Take the payment: *Print all shipping labels* appears; the label's large barcode is the tracking number.
3. With a label printer and a saved document logo, press *Send all to printer*: the printed label shows the logo at the top.

## 18. Fourteenth update (2026-10-29): the maintenance page at the edge (Cloudflare Worker)
**Database: no.** Copy Control, Operations Web, the customer portal and the public site. Then set up the Worker in the Cloudflare dashboard with `build/edge/maintenance-worker/README.md`; until then nothing changes for visitors.

- **The Cloudflare Worker** (`build/edge/maintenance-worker/worker.js`), installed by pasting it in the Cloudflare dashboard:
  - **during a window published in Control,** it shows the maintenance page without contacting the servers, with the company's logo and name (never "Vixly") in the visitor's language. IT's pass link still opens the site;
  - **when a server fails** (502, 503, 504 or a Cloudflare 52x error, including during an update copy), it shows the same page with "not available right now". Program calls get a short JSON answer;
  - everything else goes to the servers untouched. If the Worker fails, the sites keep working ("fail open"). Control is never closed.
- **Control** sends the open windows to the Worker after every publish, cancel and *End now*, and every hour. **Control → System → Jobs** shows the hourly send as *Maintenance sent to Cloudflare*.
- **Operations Web** sends the company's name, main colour, language and website logo (100 KB or less) to the Worker when the website is published, and every night at 06:00 UTC.
- **New settings, only once the Worker is set up:**
  - Control: `Edge:MaintenanceUrl` and the secret `Edge__MaintenanceSecret`;
  - Operations Web: `Edge:BrandUrl` and the secret `Edge__BrandSecret`.

  Empty, nothing is sent; staging stays as it is.
- **Fixed: the pass link of a window closing only the staff workspaces.** It was refused on the sites. Open it under `/staff`: `{company}.vixly.ltd/staff/maintenance-pass/{code}`. Control now shows both forms after publishing.

**Checks:** follow step 6 of the setup sheet:
1. the sites work as before;
2. your sign-in history shows your real country;
3. the Jobs page shows the hourly send;
4. publishing the website sends the brand;
5. a 10-minute test window shows the branded page, the pass link opens it, and *End now* reopens it.

## 19. Fifteenth update (2026-10-29): branches as countries, company-only tasks, standard roles (package A)
**Database: yes, together with the copy.** The script removes the old *side* column, so the Operations Web and Operations API now running stop working once it runs. Do it in one go: put `app_offline.htm` on Operations Web and Operations API, run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `BranchesAsCountries`), copy both, then remove `app_offline.htm`. The customer portal, Control and the public site do not change. Design: project document *Branches, warehouses and staff roles* (2026-10-29).

- **A branch is now a country or market you serve** (for example United States, Haiti); its warehouses are the real places.
  - **Locations → branch:** choose its **country**, and optionally its **legal identity** there (legal name, tax number, lines the country requires on invoices). The address becomes **Main office (optional)**. The *origin / destination / both* choice is gone: your routes and each warehouse's roles decide what goes where.
  - **Each branch's country is filled from its address** by the script. Nothing else changes in your branches; rename them yourself (owner, 2026-10-29), for example Fort Lauderdale → *United States* and Les Cayes → *Haiti*.
  - **A warehouse must be in its branch's country**, checked when it is saved.
  - **Invoices** issued at a warehouse print its branch's legal identity when one is set; otherwise the company's, as before.
  - A branch without an office does not show on your website.
- **Company-only tasks.** Staff, roles, devices, company settings, branches and warehouses, services, charges, carriers, inspection rules, the website and the audit log now work **only in a role given for the whole company**. Given for a branch or a warehouse, they do nothing. The role form marks them *company level only*.
- **Device approval is an ordinary permission:** *Approve new devices* and *Release devices* can be in any company role (for example a Security administrator), given for the whole company. The Owner and Administrators keep them.
- **Standard roles:** the first time someone opens Roles or People, every company gets nine ready roles: Security administrator, Finance, Customer service, Branch manager, Warehouse manager, Counter clerk, Cashier, Warehouse worker, Driver. They are named in the company's language and fully editable; your own roles are untouched, and a name you already use gets " 2".

**Checks:**
1. Run the script; then *Locations* shows each branch with its country flag.
2. Open a branch: country, legal identity and *Main office (optional)*; no origin/destination.
3. Try to add a US warehouse to the Haiti branch: it is refused.
4. Open *Roles*: the nine standard roles are there.
5. Open a role: staff, roles and devices permissions say *company level only*.

## 20. Sixteenth update (2026-10-29): find one customer, the customer list for the company only (package B)
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `CustomerLookup`), then copy Operations Web and Operations API. The script only adds a permission to roles; the sites keep working while it runs, but do not edit a role between the script and the copy. The customer portal, Control and the public site do not change. Design: *Branches, warehouses and staff roles*, R-4.

- **New permission *Find a customer*.** Staff who have it, and not the customer list, see **Customers → Find a customer**: they type the customer's full phone number, email or customer code and get that one customer, never the list. One exact match opens the customer's page.
- **The customer list is now company level only.** *See the customer list* works only in a role given for the whole company; given for a branch or a warehouse it does nothing.
- **Every lookup is recorded** in the audit log (area *Lookups*), with the customer found but never what was typed.
- **Limit:** someone without the customer list can do at most **120 lookups an hour** (the design said 60; 120 leaves room for a busy counter). After that they are told to wait.
- **The front desk and the cashier** use the same lookup, so they are recorded and limited the same way.
- **Your roles:** every role that had *See the customer list* also gets *Find a customer*, so nobody loses anything. Standard roles made from now on: Counter clerk, Cashier, Branch manager and Warehouse manager get *Find a customer*; Finance and Customer service keep the list. If your standard roles were already made, untick *See the customer list* on those four if you want them limited.

**Checks:**
1. Run the script, copy both sites.
2. Give a test person a role with only *Find a customer*, for a branch. Their *Customers* opens *Find a customer*, with no list.
3. Search a name: nothing. Search an exact email: the customer's page opens.
4. As the owner, open *Audit*, area *Lookups*: the lookup is there, without the email.

## 21. Seventeenth update (2026-10-29): support agents, outside accounts, call tickets (package C)
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `SupportAgents`: a new table for call tickets and five new columns on staff accounts, all empty), then copy Operations Web and Operations API. The sites keep working while the script runs. The customer portal, Control and the public site do not change. Design: *Branches, warehouses and staff roles*, section 9.

- **Support agent role.** The first time someone opens Roles or People, every company gets a tenth standard role, *Support agent*, with one permission: *Answer callers about one shipment*. Give it for the whole company.
- **Outside accounts.** On a staff member's page, *Outside account*: tick *This is an outside account*, then choose the end date, the working days and the times (in the company's time zone). An outside account can only use *Support calls*, whatever its roles say; outside its days and hours, or after the end date, it cannot sign in and its open session stops working. The Owner, an Administrator or a partner's agent can never be one.
- **Support calls** (`/staff/support`), for the agent:
  1. The caller's full phone number: only their first name and last initial, customer code, and *Good standing* or *Please refer to billing*. Never an amount.
  2. A tracking number: the company's, or the carrier's for a package. It opens only if the shipment or package is the caller's (they sent it, or their phone is the recipient's). Then: the milestones, holds, destination, amount due or paid, the customer's masked phone and email, and city. Other packages of the shipment only as a count.
  3. Without a matching phone: the status only, by the company's tracking number. A carrier's number needs the phone.
  4. A call ticket for staff, with what the caller asks. The agent changes nothing else. The page cannot be printed.
- **Call tickets** (`/staff/support/requests`), for staff with *Manage customers* for the whole company (Customer service): open ones oldest first, closed ones; close with a note. The customer never sees them.
- **Recorded and limited:** every phone and tracking number lookup is in the audit log (area *Support calls*), never the phone typed; at most **60 lookups an hour** per agent. Call tickets are in the area *Call tickets*.
- **Fix to package B:** the audit log's area list now has *Customer lookups* (it worked by link only).

**Checks:**
1. Run the script, copy both sites, open *Roles*: *Support agent* is there.
2. Invite a test agent with *Support agent* for the whole company; on their page, make it an outside account for today.
3. As the agent: *Support calls*, a customer's phone, then one of their tracking numbers: the shipment opens with masked contact. Another customer's number: nothing.
4. Open a call ticket; as the owner, *Call tickets* shows it; close it.
5. Change the agent's days to tomorrow only: the agent's *Support calls* no longer opens.

## 22. Eighteenth update (2026-10-29): a Support chapter in the menu
**Database: no.** Copy Operations Web and Operations API (after section 21's script).

- **Support** is a new chapter of the staff menu, just above *Technical*, with *Support calls* (agents), *Call tickets* (customer service) and *Package tickets* (the customers' missing-package tickets, which before had no menu entry).
- **The workspace** shows *Open call tickets* to customer service; the counter *Open tickets* is now called *Open package tickets*.

## 23. Nineteenth update (2026-10-29): one ticket desk, departments, escalation
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `TicketDesk`), then copy Operations Web and Operations API. The script moves the call tickets of section 21 into the tickets table and removes their old table, so put `app_offline.htm` on Operations Web and Operations API while it runs. The customer portal, Control and the public site do not change. Design: project document *One ticket desk* (2026-10-29).

- **One desk:** *Support → Tickets* holds the customers' missing-package tickets and the tickets support agents open during calls. *Call tickets* is gone (its address leads to the desk).
- **Topics decide the department.** Missing or wrong package: the warehouse's staff. Billing and payment: Finance (invoices or payments). Pickup, delivery, recipient: customer service and the branch's shipment staff. Damage or claim: customer service and insurance. Other: customer service. Only that department sees the ticket; the Owner and Administrators see all.
- **The agent picks the topic** when opening a ticket from a call.
- **Taken by:** *I'm on it*, *Give* to a colleague of the department, *Release it*; answering also takes it. *Move* sends it to another department (not a customer's missing-package ticket).
- **Filters:** state (open, new, taken, answered, escalated, resolved, all), topic, warehouse, *Taken by me*.
- **A support call's ticket stays internal:** staff add notes; the customer is never emailed about it.
- **Escalation:** nobody took a ticket after **4 hours**: one email to the department's managers (those with the department's rights for the whole company; if none, the Administrators; if none, the Owner). Still not resolved after **3 days**: one email to them and the Owner. Set both under *When managers are told* on the desk (settings rights). A job runs every 15 minutes (*ops.tickets.escalations*); escalated tickets show *Escalated* and come first.
- **Workspace counters:** *Open package tickets* (warehouse), *Open billing tickets* (Finance), *Open customer service tickets* (customer service).
- **Audit:** areas *Tickets* and *Support agents* added to the audit list.

**Checks:**
1. Script, copy, then *Support → Tickets* opens the desk.
2. As an agent, open a call ticket with topic *Billing and payment*; a person with only the parcels rights does not see it, a person with invoices rights does.
3. *I'm on it*, then *Release it*; *Move* to *Other*.
4. With a ticket nobody took for more than the hours set, the next run of the job sends the managers one email.

## 24. Twentieth update (2026-10-29): website themes, fonts, air and sea photos (website themes, step 1)
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `WebsiteThemes`: eight new columns on the website settings, all with defaults; nothing moves), then copy Operations Web and Operations API. The customer portal, Control and the public site do not change. Design: project document *Company websites: themes, tiers and the guided builder* (2026-10-29).

- **Three themes** for a company's website: *Classic* (today's page, every company's default), *Horizon* (dark, bold opening with a route drawing, key figures, dark and light sections in turn) and *Air & Sea* (bright, a large photo, air and ocean side by side, locations near the top). Every theme shows the company's own content; tracking, sign-in, account creation, languages and the footer links are always there.
- **Fonts:** Standard, Manrope, Plus Jakarta Sans, DM Sans and Lora (serif titles), served by the site itself (no font service).
- **Air and sea photos:** two new image slots on the *Website* page for the Air & Sea theme; original illustrations in the company's colours until they are uploaded.
- **Preview side by side:** the *Website* page has *Preview: Classic / Horizon / Air & Sea*; each opens the draft in that theme without saving. Only the Owner's preview can do this.
- **Plans:** choosing a theme or font and uploading the air and sea photos need the plan feature `portal_theme_customization` (the one that already gives own colours). Without it the choices are locked in the editor; a website already published keeps its theme, font and photos (nothing breaks on a downgrade).
- **Key figures** (Horizon): services, countries and locations counted from the company's own setup; a zero is not shown.
- **Fix:** the *Website* page no longer shows the document and label logo cards (they belong to the *Company* page and could not be uploaded there).
- **Help:** new article *Your website: theme, font and photos* (EN/FR/ES).
- **The global script now ends with a status table:** the server and database it worked in (check both: an SSMS query tab can be connected to another server than Object Explorer), and for each schema the newest migration in the file and in the database, with *UP TO DATE* or *NOT UPDATED*. If the file column is older than the migration named in these notes, SSMS ran an old copy of the file: close the tab and open the file again.

**Checks:**
1. Script, copy, then *Website*: the *Theme and font* box and the three *Preview* buttons are there.
2. *Preview: Horizon* and *Preview: Air & Sea* open in a new tab with your content; the public site still shows Classic.
3. Choose *Air & Sea* and *Manrope*, save, publish: the public home page changes; check it on a phone width.
4. Upload an air cargo photo: it replaces the illustration in the air panel after publishing.
5. On a company whose plan lacks theme customisation: the box is locked, the previews still open, the published site stays as it was.

## 25. Twenty-first update (2026-10-30): shipments per month in the plans (shipment cap)
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migrations `ShipmentCap` in Platform and in Operations: a price column on plan versions, a new table `platform.TenantShipmentUsage`, three columns on `ops.TenantSettings`; nothing moves). Then copy Control (Platform.Web), Platform.Api, the public site, Operations Web, Operations API and the customer portal. Design: project document *Shipments per month* (2026-10-29).

- **Control, plans:** a plan version gains **Shipments per month** (0 = no cap) and **Price per extra shipment**, in the draft form and the versions table. Plans already published have no cap until a new version sets one. TechCrafters administrators decide the numbers.
- **Public plans page:** a capped plan shows "Up to N shipments a month, then P each".
- **Control, tenant page:** the limits table shows the cap ("No cap" when 0) and the shipments counted for the latest month; the limit override works for the cap too.
- **Counting (Operations):** every shipment created in the company's calendar month, in its time zone: counter, portal and receiving. Cancelled shipments do not count. Every hour Operations sends each company's count to Platform (job `ops.plans.shipment_cap`); in the first 3 days of a month it also sends last month as final.
- **Charging:** when a month is final, Platform adds a one-time charge "Extra shipments YYYY-MM: N x P" to the subscription (shown in its history, audit `platform.subscriptions.shipments_charged`), billed on the next invoice. Each month is charged once. Under the cap, or without a cap, nothing is charged.
- **Warnings:** at 80%, 100%, 125% and 150% of the cap, one email to the Owner per level and month, and a notice on the workspace for those who manage the settings.
- **The stop:** above 150% of the cap, new shipments at the counter and in the portal are refused until the company upgrades or the month ends. The first time a company goes above 150% is its **grace month** (once per company): nothing stops, extra shipments are still charged. Receiving, payments, dispatch and releases never stop. In the portal the customer is only told new requests are paused.
- **Platform not reachable:** nothing is refused.
- **Help:** new article *Your plan's shipments each month* (EN/FR/ES).

**Checks:**
1. Script, copy, then in Control open a plan, start a draft: the two new fields are there; publish a test plan with a small cap (for example 3) and a price.
2. Put a test company on that plan. Create 4 shipments at its counter: the workspace notice appears for the Owner, the Owner gets the 80% and 100% emails within the hour.
3. Keep going past 150% (5 with a cap of 3): this first time it is the grace month and nothing stops; the Owner gets the grace email.
4. In Control, the tenant page shows the shipments counted for the month.

## 26. Twenty-second update (2026-10-30): plan modules (Vixly Lite) and the Subscriptions usage column
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `PlanModules` in Platform: it adds the seven new plan features to every plan version already in the database, so every existing plan keeps everything it had; nothing else changes). Then copy Control (Platform.Web), Platform.Api, the public site, Operations Web, Operations API and the customer portal. Design: project document *Vixly Lite* (2026-10-30).

- **Control, plans:** seven new plan features, one per module a plan may leave out: **Customer portal**, **Insurance**, **Credit accounts**, **Supplies**, **Home delivery**, **Support desk**, **Bills and profit**. A plan version without one of them leaves that module out. Existing plan versions get all seven from the script. A new plan (for example Lite) is made in Control by a TechCrafters administrator: leave the seven features unticked, set the shipments per month, the licences and the warehouses, and the prices. Nothing about Lite is in the code.
- **Control, Subscriptions:** a new column *Shipments* shows each company's shipments counted for the latest month.
- **Public plans page:** the new features show in each plan's list.
- **Operations, a module left out:** its pages leave the menu and the workspace task links, and answer *Not found*; its permissions are withheld from every role (the roles keep them, so they come back with a larger plan).
  - *Customer portal:* the company website shows no sign-in or account buttons (the hero offers tracking instead); the portal answers that the account is unavailable; staff enter customers themselves from **Customers > New customer** (name, email, phone, language; the email is required and unique).
  - *Insurance:* no insurance products at the counter; an insured shipment is refused.
  - *Credit accounts:* no bill-my-account at the cashier.
  - *Supplies:* no supplies at the counter (on a shipment or as an order).
  - *Home delivery:* pickup only, whatever the company settings say.
- **Platform not reachable:** every module stays on.
- **Help:** new article *What your plan includes, and entering customers* (EN/FR/ES).

**Checks:**
1. Script, copy, then in Control open each live plan: the seven new features are ticked.
2. In Control, Subscriptions: the *Shipments* column is there.
3. Make a test plan without the seven features and put a test company on it. Within 5 minutes its workspace has no Insurance, Credit, Supplies, Delivery, Support, Tickets or Bills in the menu; **Customers** has *New customer*; its website has no sign-in buttons.
4. Put the test company back on its plan: everything returns within 5 minutes.

## 27. Twenty-third update (2026-10-30): side menu keeps its place; plan features on the public plans page
**Database: no.** Copy Control (Platform.Web), Platform.Api, the public site and Operations Web.

- **Side menu (workspace and Control):** a section the user closes stays closed, and the menu keeps its scroll after each click.
- **Public plans page:** the seven plan modules (customer portal, insurance, credit accounts, supplies, home delivery, support desk, bills and profit) show under their own names. Before, once the section 26 script had run, each showed as "Data export".

**Checks:**
1. Close a menu section, click another page: it stays closed. Scroll the menu down, click an item: the menu stays where it was.
2. vixly.ltd/plans: no repeated "Data export" line; each plan lists the modules it includes.

## 28. Twenty-fourth update (2026-10-30): the Air & Sea home page becomes a full sales page
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `LandingMarketing` in Operations: three columns on the website settings, draft and published, and a new table `ops.SiteTestimonials`; nothing moves). Then copy Operations Web. Help: new article *Your home page: figures, rates and customers' words* (EN/FR/ES).

- **New Air & Sea layout:** a full-width hero with the company's main image under a brand-colour band, the headline, a small line above it, up to three promises, the two buttons and the tracking box over its lower edge. Then key figures, how it works, the air and ocean stories, other services, rates with an estimate, testimonials, why us, locations, questions and the closing call to action. Classic and Horizon do not change.
- **Key figures, real only:** packages delivered (counted from shipments picked up or delivered, rounded down, shown from 500, never typed in), delivery times per service (the company's words), pickup points, and one figure of the company's own.
- **Rates with an estimate:** when the company publishes prices, the home page shows its published lists (first bands) and an estimate for one package by service, pickup point and weight, from the same pricing engine as the counter; always labelled as an estimate (no customs, taxes or insurance). Works without script.
- **Customer testimonials:** *Your website > Customer testimonials*: staff record the customer's own words, name as agreed, place, rating and source, and must confirm the customer agreed to be quoted (recorded with who and when). Up to six shown, in order; show, hide or remove. No testimonial, no section.
- **New texts** in the website editor, in three languages: small line above the headline, promises, delivery times, own figure, air and ocean stories (title, text, up to four promises), why us (up to four cards), closing title and text. Three new switches under Sections: packages delivered, rates, testimonials.

**Checks:**
1. Script, copy, then in a company's workspace open *Your website*: the new text groups, the three switches and *Customer testimonials* are there.
2. Preview Air & Sea: the hero is full width; sections without content do not show.
3. With prices published, the estimate answers for a weight to a pickup point; with a service not published it says there is no published price.

## 29. Twenty-fifth update (2026-10-31): suspend, reactivate, close or ban a customer; the customer's shipments
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `CustomerBans` in Operations: one column `SuspendedUntil` on `ops.Customers`). Then copy Operations Web, the Operations API and the customer portal. Help: new article *Suspend, reactivate, close or ban a customer* (EN/FR/ES).

- **Fix:** the customer page never showed its status panel (a value was not passed to the page), so no one could suspend or close a customer. It shows now for those who manage customers.
- **Four actions with a reason each:** *Suspend* (optionally until a day: the account is active again by itself that day, checked every hour), *Reactivate* (also reopens a closed account), *Close the account* (can be reopened), *Ban* (breaks the terms; permanent). Ban and reopening a closed account: the Owner and administrators only.
- **A ban also blocks** the customer's email and phone: a new portal sign-up with them gets the usual screen and no account; staff entry (Vixly Lite) and a phone change in the portal are refused.
- **The customer is told by email** every time, in their language, without the internal reason.
- **Work in progress continues;** a customer who is not active cannot be billed on credit (pays before release). Portal sign-in and password reset are refused for banned customers, as for suspended and closed ones.
- **Customer page:** new *Shipments* list (latest 20: number, date, service, route, parcels, status, each linked); the credit panel is gone (credit accounts only from *Credit*).

**Checks:**
1. Script, copy. Open a customer as the Owner: the status panel is at the bottom, with *Ban*; the *Shipments* list is there; no credit button.
2. Suspend a test customer until tomorrow: the page says until when, and the customer gets the email.
3. Ban a test customer: no action is offered any more; a portal sign-up with the same phone creates no account.

## 30. Twenty-sixth update (2026-10-31): the new shipping label with the service code
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `ShippingLabelCodes` in Operations: one column `LabelCode` on `ops.ShippingServiceSetups`, empty for existing companies; empty means the default code). Then copy Operations Web and the Operations API (no change on the print helper). Help: *Shipping services* updated (EN/FR/ES).

- **Service code on the label:** each service has a three-letter label code, printed large at the top right of the 4 x 6 label so the warehouse sorts by eye. Defaults: Air standard VXA, Air express VXE, Ocean consolidated and Ocean full container VXS, Ground VXG. *Settings > Shipping services* gains a *Label code* column: exactly 3 letters A to Z, stored in capitals (also checked by the database); two services may share one.
- **A box per mode:** air solid black, ocean striped, ground outlined; express adds an *EXPRESS* band across the top.
- **New layout (Zebra ZPL and PDF alike):** logo, ship date and origin warehouse; route and service; recipient in capitals, city with a *PICKUP* (black) or *HOME* (outlined) tag on the right; the tracking barcode across the row with its number centred; weight, *INSURED* / *CONSOL* when they apply, piece n / N; the parcel barcode with its number; the shipment number at the foot, in print only (no barcode). No customer number (the customer is often the sender) and no contents (a thief would read them). The 2 x 1 parcel ID label does not change.

**Checks:**
1. Script, copy. *Settings > Shipping services*: the *Label code* column shows VXA, VXE, VXS, VXS, VXG; typing "VX" or "VX1" is refused.
2. *Company > Document logo > Sample label*: the new layout.
3. Print a shipping label on a Zebra at the dock: the code box and the barcodes print and scan.

## 31. Twenty-seventh update (2026-11-01): items in parcels, customs codes and the item catalogue
**Database: yes.** Run the whole global script `build/scripts/sql/vixly-v4-database.sql` (migration `ParcelItems` in Operations: new tables `ops.ParcelItems` and `ops.ItemCatalogue`, two columns on the company settings; nothing moves). Then copy Operations Web, the Operations API and the customer portal. Help: new article *Items and customs codes* (EN/FR/ES).

- **Customers declare item by item:** *Announce a package* (portal) asks for each item in the customer's own words, how many, the value of one, new or used. The package's contents and value are made from the items. Customers are never asked for a customs code.
- **At the counter:** the parcel row keeps contents and value as the first item; *More items in this box* takes up to four more.
- **Item catalogue** (*Item catalogue*, back office): filled once with about 150 everyday courier items and their 6-digit customs codes, with the words customers use (English, French, Spanish, Creole). The company changes it freely; it is never filled again once the company removed items. When a customer's words match, the description, code and unit are filled in by themselves; the country of origin is never guessed.
- **Items to review** (warehouse operations): the parcels at origin with an item missing its customs code or origin. On the parcel page, the new *Items* panel: description on documents (catalogue suggestions), customs code, origin (from the "Made in…" label), unit, *Add to the catalogue*. The customer's words, quantity and value are never changed by staff.
- **The rule before bundling, off until the company switches it on** (*Item catalogue* > *Require codes and origin*): from that moment, a new parcel cannot go into a bundle or a box, and its dispatch cannot close, until every item has a code and an origin. Parcels received before are never stopped, so nothing in progress is blocked.
- A customer's corrected declaration (hold answer) replaces the parcel's items with one item to classify again.
- No document changes yet: the commercial invoice, the export line and the battery question come next.

**Checks:**
1. Script, copy. Open *Item catalogue*: about 150 items are there.
2. Announce a package on the portal with two items: the package shows "2 x …, 1 x …" and the sum of the values.
3. Open a parcel with items: the *Items* panel shows the code suggested for a known item; enter the origin, save; the parcel leaves *Items to review*.
4. Only when the team is ready: *Require codes and origin*. A new parcel without its origin is refused at bundling with the item named.

## 32. Twenty-eighth update (2026-11-01): the Operations icon at staff sign-in; "Get started" on the plans page
**Database: no.** Copy Operations Web and the public site. No script.

- **Staff sign-in:** the company's website logo (squeezed into a square, or initials when none was published) is replaced by one fixed **Operations icon**, a parcel with a route arrow, the same for every company. It also replaces the initials in the top bar, marks the other sign-in pages (forgot password, verify, recovery, device) and is the browser tab icon of the staff workspace, the scan station and the screens. It never shows the platform's name.
- **The company is named in the subtitle:** "Sign in to the Galeo Logistics workspace." (FR/ES too), so staff see which company they sign in to.
- **Public plans page:** the plan button says **Get started** (Commencer, Empezar) instead of *Choose this plan*; the help article *Choose a plan* follows.

**Checks:**
1. Open a company's `/staff`: the parcel icon in the top bar and beside *Operations portal*, the company in the subtitle, the icon on the browser tab.
2. vixly.ltd/plans: each plan's button says *Get started*.

## 33. Twenty-ninth update (2026-11-02): Vixly on the TechCrafters Stripe account; sales reported to TechOS
**Database: yes.** Run the global script `build/scripts/sql/vixly-v4-database.sql` first (migration `SalesFeedAndCheckout`), then copy **Platform API** and **Control**.

- **Payment methods:** checkouts no longer send `payment_method_types` (refused by API 2026-09-30.endive). Stripe chooses the methods, narrowed per payment: sign-up and card saving take cards only (Apple Pay and Google Pay come with cards); pay links and invoices in USD also take a **US bank account (ACH)**; renewals charge the saved card only.
- **Bank payments are delayed:** a checkout paid by bank account is *processing*; the invoice is paid only when the bank settles, and the payment reads *Bank account (ACH)*. A failed bank payment fails the charge and the invoice stays unpaid.
- **Checkout look and statement:** Control › Payments settings has a new card, *Checkout page and bank statement*: name, logo, icon, colours (empty = Stripe Dashboard branding), the statement prefix (the account's shortened descriptor, for the wording only) and suffix (**VIXLY** set by the script). Card receipts and the new renewal reminder say the charge appears as e.g. *TECHCRAFT\* VIXLY*. Stripe allows 2 to 10 characters for the shortened descriptor, so *TECHCRAFTERS* (12) cannot be the prefix.
- **Renewal reminder:** 7 days before an annual renewal charged to a saved card (automatic charging on), the billing contact gets one email naming the card. New job *Renewal reminders* (hourly clock).
- **Sales feed to TechOS (contract version 1):** every invoice issued, payment received or reversed, void, credit and subscription change, plus daily totals, is sent to TechOS as a signed event, every minute, oldest first. The first run sends the whole history once (Galeo: its subscription, INV-2026-000001 and its payment). New page **Control › Sales feed** (`/sales-feed`): status, pending, rejected events with TechOS's error and *Send again*, *Try again now*. Staff with *payments.configure* get an email when events are rejected, when TechOS refuses the feed (400/401) and after 24 hours without an answer. Without the TechOS address or secret the feed is off; events still wait.

**Environment variables (Jude, SmarterASP; never in web.config):**

| Variable | Platform API | Control |
|---|---|---|
| `PlatformPayments__Stripe__SecretKey` (TechCrafters key, test first) | yes | yes |
| `PlatformPayments__Stripe__WebhookSecret` (Vixly's own endpoint's `whsec_…`; Control needs it too, or it reports the keys as not configured) | yes | yes |
| `PlatformSales__TechOs__Url` (staging `https://techcrafters.dyndns.ws/api/sales-sources/vixly/events`, production `https://techcrafters.ltd/api/sales-sources/vixly/events`) | | yes |
| `PlatformSales__TechOs__Secret` (the same value TechOS holds) | | yes |

**Stripe webhook endpoint** `https://api.vixly.ltd/payments/webhook` (staging `https://api.vixly.freeddns.org/payments/webhook`), events: `checkout.session.completed`, `checkout.session.expired`, `checkout.session.async_payment_succeeded`, `checkout.session.async_payment_failed`, `setup_intent.succeeded`, `payment_intent.succeeded`, `payment_intent.payment_failed`, `payment_intent.requires_action`, `refund.created`, `refund.updated`, `charge.dispute.created`, `charge.dispute.closed`.

**Checks:**
1. Control › Payments settings: publishable key and USD saved, *Check connection* succeeds; the new card shows the wording *TECHCRAFT\* VIXLY* once the prefix TECHCRAFT (the shortened descriptor set in Stripe) is entered.
2. Pay a test invoice from its pay link: the checkout shows Vixly's name, logo and colours, and offers card and US bank account. Pay $1 by card: paid, receipt mentions the statement wording.
3. Pay another $1 by test bank account: the invoice stays unpaid while processing, then is paid as *Bank account (ACH)*.
4. Registration checkout offers no bank account.
5. Control › Sales feed: *Sending: On*, pending goes to 0 within a minute, *Last answer from TechOS* set; Jobs shows *Sales feed to TechOS*; TechOS › Vixly sales shows Galeo's invoice and payment.

## 34. Thirtieth update (2026-11-02): sign-up card only; the company's time zone from the start
**Database: no.** Copy **Platform API**, **Control**, the **public site** and **Operations Web**. No script, no new setting.

- **Sign-up is card only:** the registration checkout no longer shows Stripe Link (the green *link* button and its *Bank* option). Card, Apple Pay and Google Pay stay. Pay links and invoices keep Link and the US bank account as before.
- **Time zone at sign-up:** a new company no longer starts on UTC. The sign-up form sends the browser's time zone; when it cannot (or sends something unknown), Platform takes the main time zone of the company's state or province, then of its country (Florida: America/New_York). The owner can still change it.
- **Operations follows the company:** the first time a company's workspace is used, Operations copies the company's time zone into its own settings (prices from midnight, reports, monthly cap) when they have none. A zone already chosen in Operations settings is kept; UTC is not copied. The audit shows *ops.settings.time_zone_from_company*.

**Checks:**
1. Sign up on the public site: the Stripe page shows Card (and Apple Pay or Google Pay on a device that has them), no *link* button, no *Bank* option.
2. Control › the new tenant: *Time zone* is your browser's (for example America/New_York), not UTC.
3. Open that company's workspace once, then Settings: the time zone is the company's.

## 35. Thirty-first update (2026-11-03): the sales feed says which setting stops it
**Database: no.** Copy **Control** (including its `appsettings.json`). No script.

- **Control › Sales feed:** when the feed is off, the status now names the setting: `PlatformSales__TechOs__Url` not set, not an https address, or only the site (it must be TechOS's full event address); `PlatformSales__TechOs__Secret` not set; or `PlatformSales:TechOs:Source` missing because the server's `appsettings.json` predates the feed.
- **Control's settings:** the sales feed runs in Control only. Control needs `PlatformSales__TechOs__Url` = `https://techcrafters.ltd/api/sales-sources/vixly/events` (the full address, not `https://techcrafters.ltd`), `PlatformSales__TechOs__Secret`, and the `PlatformSales` section of the new `appsettings.json` (`Source: vixly`). The Platform API does not use them.

- **`invoice.issued` always carries the service period:** a first-period invoice is issued before payment starts the subscription's period, so it now carries the period it will cover from its issue date, in the term it was priced for (TechOS, 2026-11-03). Only a one-time charges invoice (*Bill pending charges now*) has no period: `periodStart` and `periodEnd` are null.
- **Correct and send:** a rejected event gets a second button beside *Send again*. *Correct and send* writes the event again from Vixly's records as it would be written today, under a new id and the next number; the rejected one stays on record as replaced and is left out of the daily totals. TechOS keys invoices by number, so nothing counts twice.

**Checks:**
1. Control › Sales feed: *Sending: On*; *Waiting to be sent* drops to 0 within a minute; *Received by TechOS* counts up.
2. Rejected event #2 (`invoice.issued`, INV-2026-000001): click **Correct and send**. It leaves the rejected list; a new event is sent at the next run with `periodStart` 2026-10-25 and `periodEnd` 2027-10-25.

## 36. Thirty-second update (2026-11-03): companies' card keys locked; restricted Stripe keys
**Database: no.** Set the new setting first, then copy **Operations Web**, **Operations API** and the **customer portal**. No script.

**New setting (environment variable; never in web.config):** `DataProtection__KeyEncryptionKey`, 32 random bytes in base64 (44 characters). Make one in PowerShell on your PC (not the server):
`[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))`

| Pool | Value |
|---|---|
| Operations Web and Operations API | the **same** value (they share one key ring) |
| Customer portal | its own value (it has its own key ring) |
| Staging | different values from production |

Keep each value in your password manager: without it the sites can no longer read the companies' saved keys (card, text messages, webhooks, authenticator apps). A site without it shows "This site is not set up yet" with the name to set.

- **Key ring locked:** the master keys that encrypt every secret a company saves were stored in the database in clear, next to what they protect, so a copy of the database was enough to read them. New master keys are now locked with the key above, which is never in the database. At the first start with the setting, a new locked key comes into use; secrets saved earlier stay readable.
- **Card keys tied to their company:** a company's Stripe secret key and webhook secret are kept under their own purpose bound to the company; a value copied to another company's row cannot be read.
- **Restricted Stripe keys:** the card panel asks for a restricted key (rk_) and names the permissions: Checkout Sessions, PaymentIntents and Charges and Refunds on Write (Terminal Readers too with readers). A restricted key missing one of them is refused when saved. New help article *Connect your Stripe account*.
- **Stripe's newest event format:** checked that webhooks created today (2026-10-28.endive) are read correctly while calls stay on 2024-06-20.

**Checks:**
1. After setting the variable and copying: Operations `/health/ready` is Healthy; staff sign-in works; a customer can sign in to the portal.
2. Staging, with a Stripe test account: create a restricted key with only Charges and Refunds; saving it is refused (*cannot reach everything card payments need*). Add the other permissions; saving works.
3. Take a $1 test card payment at the cashier (payment page), refund it, and check the webhook deliveries in Stripe are 200.

## 37. Thirty-third update (2026-11-03): Control's key ring locked too
**Database: no.** Set the setting first, then copy **Control** and **Platform API**. No script.

**New setting:** `DataProtection__KeyEncryptionKey` on the **Control** and **Platform API** pools: the **same** value on both (they share one key ring), different from Operations' and the portal's, different on staging. Make it as in section 36 and keep it in your password manager.

- The key ring that protects Control's staff sign-in cookies and authenticator keys was stored in the database in clear, like Operations' (section 36). New keys are now locked with the key above; at the first start a locked key comes into use. Staff already signed in stay signed in.

**Checks:**
1. Control and Platform API `/health/ready` are Healthy.
2. Sign out of Control and sign in again (password and second factor).
3. A company's workspace still opens (Operations calls Platform API).

## 38. Thirty-fourth update (2026-11-03): send the confirmation email again, to a corrected address
**Database: no.** Copy **Operations Web** and **Control**. No new setting.

- **Operations, customer record:** while a customer has not confirmed their email, staff who manage customers see a *Confirmation email* panel with the address. Fix it if it was mistyped, then *Send again*. The old link stops working. At most 5 sends per customer per hour. An address already used by another customer, or by a staff member, is refused. Each send is in the audit log.
- **Operations help:** nine setup guides (website, website texts, customer accounts, plan modules, plan shipments, support calls, tickets, card payments, branches and warehouses) now name the company, and bold only the exact labels on screen. Stripe's screen names are in italics. Same in English, French and Spanish.
- **Quieter, cleaner logs:** Operations Web, Operations API and the customer portal no longer list every database command (Control and Platform API already worked this way), and all five no longer list every outgoing web call (Platform API, Stripe, TechOS). Warnings and errors still show. The three model warnings at start-up are gone: a website draft saved with no services is kept as "none" (it could have been replaced by "all" when first saved; no company was affected, since a site starts with every service on), and two settings now state their type. Clean-up jobs remove the oldest expired rows first. No database change.
- **Control, registration page:** while a sign-up waits for email verification, the *Send the link again* button now has the owner's email above it. Correct the address if it was mistyped; the link goes to the new address and the old one stops working. Same limit as the public resend. The correction is in the audit log.

**Checks:**
1. Operations: open a customer who is *Waiting for email confirmation*, send again; the email arrives and its link confirms the account.
2. Change the address to a wrong format: refused with a message. Send 6 times in a row: the 6th is refused.
3. Control: open a registration that is *Waiting for email verification*, correct the email, *Send the link again*; the page shows the new address and the email arrives there.

## 39. Thirty-fifth update (2026-11-03): customer reviews
**Database: yes.** Run the global SQL script, then copy **Operations Web**, **Operations API** and the **customer portal**. No new setting.

The script adds the review columns to `ops.SiteTestimonials` (who wrote it, when they agreed, when the company looked at it, why it was hidden), the invitation date to `ops.Customers`, and the company's switch to `ops.TenantSettings` (off for every company).

- **Customer portal:** when the company asks, customers with a delivered or picked-up shipment get a *Review us* page: stars, a short text, how their name appears ("Marie P." or "Marie", never the full name), an optional city, and whether the company may show it. One review per customer; they can change or delete it. A one-time invitation shows on the home page after the first finished shipment.
- **Operations, Your website › Customer testimonials:** a switch *Ask customers for reviews in the customer portal* (plans with the customer portal only); views *All*, *New*, *Published*, *Hidden*; customer reviews are published only with the customer's agreement, hidden with an optional reason the customer never sees, ordered with arrows, and never edited or removed by the company. *Open a ticket* sends customer service a ticket about the customer's last finished shipment. The website editor shows how many reviews are new.
- **A changed review** goes back to *New* and off the website until published again; a deleted review leaves the website at once.
- **The website** keeps showing testimonials as "What our customers say", with stars per review and no average or count (the U.S. rule on reviews, 16 CFR 465.7).
- **Help:** new Operations article *Customer reviews: ask, publish or hide*.

**Checks (staging first):**
1. Run the script; check `ops.__EFMigrationsHistory` ends with `CustomerReviews`.
2. Operations: *Your website › Customer testimonials*, tick the switch, *Save*.
3. Portal, as a customer with a delivered shipment: the home page invites you; *Review us*, send 5 stars with agreement. Operations shows it under *New (1)*; *Publish*; the home page (Air & Sea theme, testimonials on) shows it.
4. Change the review in the portal: it is *New* again and gone from the website. Delete it: gone from the list.
5. A review sent without agreement has no *Publish* button; *Hide* with a reason; *Open a ticket*: the ticket appears for customer service with *From a review*.

## 40. Thirty-sixth update (2026-11-04): counts beside the menu
**Database: no.** Copy **Operations Web** and **Control**. No new setting.

- **Operations:** *Your website* shows how many customer reviews are new; *Payments to verify* shows how many payments wait at the warehouses the person verifies for. Only people who can act on them see the numbers.
- **Control:** *Approvals* (requests the person may approve, never their own), *Company changes* (pending) and *Zelle payments* (waiting reports) show their counts. A person without the page's permission sees no number. The numbers refresh when you move to another page (at most every 30 seconds).

**Checks:**
1. Operations, as someone who verifies payments: take a Zelle payment at the cashier; *Payments to verify* shows 1; verify it; the number goes.
2. Control: report a Zelle payment from a payment link; *Zelle payments* shows 1 after moving to another page.

## 41. Thirty-seventh update (2026-11-04): measuring where pages spend their time
**Database: no.** Copy **every site** (Operations Web, Operations API, customer portal, Control, Platform API, public site). No required setting.

First step of the performance plan (vixly/planes/performance-plan-2026-11-04.md, P-1). Nothing gets faster yet: this measures, so each next fix can show its before and after.

- **Slow requests are logged:** any request over 1 second writes one warning line, for example `Slow request GET /staff/customers/{customerId} 200 in 1840 ms: 14 SQL commands in 220 ms, 1 calls in 1450 ms`. It names the route pattern, never the address, ids, tokens or emails. Change the limit with `VixlyTiming__SlowRequestMs` (0 turns it off).
- **A timing header on demand:** with `VixlyTiming__ShowHeader` set to `true`, Operations staff pages (owners only) and Control (signed-in staff) carry a `Server-Timing` header with the SQL time and count, the calls to other sites, and the total. Browsers show it under *Network › Timing*. Never on the public site, the customer portal or the APIs. Off by default.

**Checks (staging):**
1. Set `VixlyTiming__ShowHeader=true` on the Operations Web pool, recycle, sign in as the owner, open the home page; the browser's Network tab shows `sql`, `calls` and `app` timings.
2. Sign in as a staff member who is not the owner: no `Server-Timing` header. The customer portal never has one.
3. Use the sites for a day, then send me the `Slow request` lines from the logs: they choose the order of the next fixes. Then set `VixlyTiming__ShowHeader` back to `false`.

## 42. Thirty-eighth update (2026-11-04): faster pages, no waiting on Control, staggered jobs
**Database: no.** Copy **every site** (Operations Web, Operations API, customer portal, Control, Platform API, public site). No required setting.

Steps P-3, P-4 and P-5 of the performance plan (vixly/planes/performance-plan-2026-11-04.md). P-2 (the company filter) is set aside by the owner for now.

- **P-3, each lookup once per page:** the signed-in staff member, their rights, the roles, the warehouses, the company settings and the brand are read once per request and reused for the rest of it. Measured on a copy: a simple staff page from 14 database commands to 8, the home page from 51 to 29, *Staff* from 36 to 21. The kept copy belongs to one request and one company: it is forgotten at every save, and it is never given to another company or to system work. Removing someone's access still takes effect on their next click.
- **P-4, pages do not wait on Control:** after a minute, the company's saved answer from Control (and, after 5 minutes, its plan features) is still used while one call refreshes it in the background. A saved answer is never used past **10 minutes** while Control can be reached; the page then waits for Control, as before. A suspension or closure from Control's event feed still clears it at once, and a refresh already under way can no longer bring it back. When Control cannot be reached, the last good answer is still used for up to 24 hours (owner, 2026-10-20), unchanged.
- **P-5, staggered jobs:** the background jobs of Operations Web and Control no longer all start with the site. The first starts 20 seconds after start-up, each next one 5 seconds later (`VixlyJobs__StartDelaySeconds`, `VixlyJobs__SpacingSeconds`; optional). Each job's own rhythm is unchanged.
- **P-5, a pre-built database model is not possible:** Entity Framework refuses to pre-build a model that has query filters, and the company filter is one. The model (about 2 seconds) is built once when a site starts, so the fix is to keep the sites from going to sleep (below).

**To do once (hosting):** create a free monitor at an uptime service (for example UptimeRobot) that calls each address below every 5 minutes. `/health/live` shows only the word "Healthy": no data, nothing about the database.

| Site | Address |
|---|---|
| Public site | `https://vixly.ltd/health/live` |
| Control | `https://control.vixly.ltd/health/live` |
| Platform API | `https://api.vixly.ltd/health/live` |
| Operations Web | `https://galeo.vixly.ltd/health/live` |
| Customer portal | `https://galeo.vixly.ltd/customer/health/live` |
| Operations API | `https://ops-internal.vixly.ltd/health/live` |

One company's address keeps Operations Web and the portal awake for every company: they are the same sites.

**Checks (staging):**
1. With `VixlyTiming__ShowHeader=true`, the owner's home page shows a much smaller `sql` count than before (about half).
2. Leave Operations idle for 2 minutes, then open a page: it no longer waits on Control (no `calls` time in the header, no `Slow request` line with a call to Control).
3. Suspend a test company in Control: its site shows the suspension within a minute, as before.
4. After a recycle, the log shows the jobs starting one after another over about a minute, the first about 20 seconds after start-up.
5. After a day with the monitors on, the `Slow request` lines from the first visit of the morning are gone.

## 43. Thirty-ninth update (2026-11-04): Operations pages do less of the same work
**Database: no.** Copy **Operations Web** and **Operations API**. No setting.

Feature harmonization, Operations part (vixly/planes/feature-harmonization-2026-11-04.md, H-1 to H-5). Every check stays where it was; the pages read the same data, fewer times and less of it.

- **H-1, the company name without the website texts:** the staff pages, documents, labels and emails that only show the company's name (and the customer portal's brand) read it on its own, instead of loading the whole brand with every website text in every language.
- **H-2, the signed-in staff member in one database command** instead of two.
- **H-3, the two menu counts in one command.**
- **H-4, the home page's counters in one command:** only the counters the person may see, each over their own warehouses, as before.
- **H-5, a warehouse or shipment read again in the same request** is the one already read.

Measured on a copy with the demo day's data, every menu page and one detail page each: **855 database commands down to 647 (24% fewer)**. A typical list or settings page goes from 10 to 7, the home page from 33 to 18.

**Checks (staging):**
1. With `VixlyTiming__ShowHeader=true`, the owner's home page and a list page (Customers, Invoices) show about a third fewer `sql` commands than with section 42.
2. The home page counters show the same numbers as before for the owner and for a staff member limited to one warehouse.
3. The menu counts (*Your website*, *Payments to verify*) still appear for whoever may act on them.
4. A label, a receipt and an invoice still carry the company's name.

## 44. Fortieth update (2026-11-04): the customer portal stops waiting in line
**Database: no.** Copy the **customer portal** (`/customer`). No setting.

Feature harmonization, customer portal part (vixly/planes/feature-harmonization-2026-11-04.md, H-6 and H-7). Every call is still checked by Operations: signed single-use token, plan, session and ownership.

- **H-6, calls side by side:** pages that ask Operations two or three things that do not depend on each other now ask them at the same time: *Invoices* (invoices and credit), *Profile* (profile and notices), *Review us* (review and profile), *Home* (profile and the review invitation), *Announce a package* and the shipment forms (choices and packages, or the shipment being changed), and a shipment's page (the shipment and its driver). The page waits for the slowest call instead of for each in turn.
- **H-7, no waiting every minute for the brand:** the company's brand is still kept 60 seconds; after that the kept brand is used while one call refreshes it in the background, never past 10 minutes. Before, the first visitor each minute waited for Operations. Which company a host belongs to (it says whether the company is live or suspended) is still asked at most every 60 seconds, as before (section 45).

**Checks (staging):**
1. Open *Invoices*, *Profile* and a shipment's page: they show what they showed before.
2. Change the company's name or colours in the website editor and publish: the portal shows the change within about a minute, as before.
3. Sign out in another tab, then open *Invoices*: the portal goes to sign-in.

## 45. Forty-first update (2026-11-04): Control loads each page once
**Database: no.** Copy **Control**, **Platform API** and the **customer portal**. No setting.

Feature harmonization, Control and Platform API part (vixly/planes/feature-harmonization-2026-11-04.md, H-8 to H-13).

- **H-8, each page loads once (owner, 2026-11-04):** signed-in pages no longer render first on the server and then again in the live connection; they render once, in the live connection. On first open a page shows a short moment before it fills in; moving between pages is unchanged. The sign-in page and the help pages are served as before (help answers a hidden or unknown article with a real "not found").
- **H-9, one permission read per action:** an action reads the person's rights once and its buttons reuse that answer, instead of reading them again for each button. Every new action reads afresh, and an answer is never reused after 5 seconds, so a removed right applies from the next action, as before.
- **H-10, the session check reads only what it checks:** whether the account is active, its level, name and language, instead of the whole staff member with roles, departments, passkeys and recovery codes, on every request and every minute of an open page.
- **H-11, a company's plan choices read its limit overrides once,** not once per plan.
- **H-13, a company lookup works out the legal state once,** from the company already loaded (it was twice, each time reloading the company and the terms). Operations makes this call for every company every minute or so.
- **Independent review, applied:** the customer portal again asks which company a host belongs to at most every 60 seconds and never serves an older answer, because that answer is what stops a suspended company's portal (section 44 had served it while refreshing); the sidebar's sign-out button sends the page's own sign-out form, so it keeps a valid token now that the sidebar renders only in the live connection; a permission answer is filed under the action it was read for.

**Checks (staging):**
1. Sign in to Control: the overview fills in after a short moment; open a tenant, the subscriptions and the approvals: they show as before.
2. Remove a right from a test staff member while they are signed in: their next click is refused, as before.
3. Deactivate a test staff member: their open page signs out within a minute, as before.
4. Help: an article opens; a wrong address shows "not found".
5. A company's site and staff workspace still open, and a company with overdue terms still shows read-only.

## 46. Forty-second update (2026-11-04): a role for one branch, said plainly
**Database: no.** Copy **Operations Web**. No setting.

Owner, 2026-11-04: "I cannot assign a branch manager to Les Cayes branch." The Owner could; the form misled. *Administrator* was chosen in advance as the first role, and the Administrator role is for the whole company, so a branch with it was refused with "Choose a branch or warehouse you are allowed to manage."

- **No role chosen in advance:** *Invite a person* and *Give a role* on a person's page start at *Choose a role*; the form is not sent until a role is chosen.
- **A message that says why:** the Administrator role with a branch or warehouse is refused with "The Administrator role is for the whole company. Choose Whole company, or a role such as Branch manager for one branch or warehouse." (French and Spanish too). A branch or warehouse that is not the company's still gets the old message.
- **Tested:** inviting a Branch manager for Les Cayes, giving an existing person that role from their page, and both refusals.

**Checks (staging):**
1. *Staff › Invite a person*: the role list shows *Choose a role*; choose *Branch manager* and *Branch: Les Cayes*: the person is invited.
2. Choose *Administrator* and a branch: the new message.

## 47. Forty-third update (2026-11-04): a sensitive action goes through after its code
**Database: no.** Copy **Operations Web**. No setting.

Owner, 2026-11-04: "after filling the form I am asked to confirm by entering my authenticator app code; when I do so, the invitation does not go through, I have to do it a 2nd time." True of every staff action that asks for a fresh code (about 28: inviting staff, roles, the company's details, payment settings, API keys, credit, bills...): after the code, the page came back empty.

- **The action continues:** when an action needs a fresh code, what was submitted is kept; after a correct code, it is sent again by itself and goes through. With scripts off, a *Continue* button sends it.
- **How it is kept:** in a cookie only this site can read (encrypted and signed by the server), tied to the signed-in session, used once and gone after 5 minutes. Nothing of the form goes into the web address. The old form token is never kept; the action is sent again with a fresh one and goes through all its checks (rights, the fresh code, double-click protection).
- **Only its own code page sends it:** each kept action gets a random step number, put in the address of its code page. A code entered on any other code page (opened by hand, or for another action) never sends it, and any action asking for a code drops the one kept before it.
- **Once, checked on the server too:** two tabs, or a copied cookie, cannot send it twice.
- **A wrong code** keeps the action waiting for the next try.
- **Not carried, as before (back to the page after the code):** uploads (the document logo, website images) and forms holding a secret (payment keys, webhook secrets, the text-message token, passwords), so a secret is never written back into a page.

**Checks (staging):**
1. Wait more than 5 minutes after signing in, then invite a person: after the code, the person is invited, with no second try.
2. Enter a wrong code first, then the right one: the invitation still goes through.
3. Change the document logo after 5 minutes: after the code, the page comes back to choose the file again (as before).
4. Start an invitation after 5 minutes, leave the code page, open */staff/confirm* by hand and enter a code: nobody is invited.
5. Save the payment settings with a new secret key after 5 minutes: after the code, the page comes back to enter it again (as before).

## 48. Forty-fourth update (2026-11-04): a Settings chapter in the staff menu
**Database: no.** Copy **Operations Web** (the texts are inside it). No setting.

Owner, 2026-11-04: Back Office had 23 entries. What is set up once now has its own chapter, **Settings**, just above Technical.

- **Settings:** General settings (was *Settings*: currency, units, time zone, numbering, sign-in security), Invoices and taxes, Payment methods, Credit settings, Pickup settings, Delivery settings, Bundle settings, Events settings, Inspection settings (was *Inspection rules*) and Report settings (was *Report rules*). The three renamed pages carry the new name as their title too, in English, French and Spanish.
- **Back Office** keeps Bills, Profit, Reports, Locations, Services, Item catalogue, Charges, Supplies, Carriers, Insurance, Staff, Roles and Company. Roles stays next to Staff: a role is chosen with every invitation.
- **Nothing else changes:** the same addresses and rights; a chapter with nothing a person may open stays hidden. The help articles name the new places.

**Checks (staging):**
1. As the owner: the menu reads Front Office, Warehouse Operations, Back Office, Support, Settings, Technical; Settings holds the ten pages above, and *General settings* opens the page that used to be *Settings*.
2. As someone without the settings rights (a warehouse worker): no Settings chapter.

## 49. Forty-fifth update (2026-11-05): send a staff invitation again, to a corrected address
**Database: no.** Copy **Operations Web** (the use case is inside it). No setting.

Owner, 2026-11-05: on staging the invitation email never left (the mail password was not set yet), nothing tried again, and the same email could not be invited twice. "Give user a way to fix the email in case there was an error."

- **Send the invitation again:** a person's page shows an *Invitation* panel while they have not set up their account (also once the 72 hours are over), with their email address ready to correct and *Send the invitation again*. A new link goes out and every earlier link stops working.
- **A mistyped address is corrected there:** never to another staff member's address or a customer's.
- **The same rules as inviting:** the right to invite and give roles, everything the person's roles give, and a fresh code (the action goes through after it, section 47). Only the Owner sends an Administrator's invitation; the Owner's own invitation stays in Control. At most 5 links an hour per person, the first invitation included. Who sent it, and from which address to which, is in the activity history.
- **When the email cannot leave:** inviting no longer ends on an error page. The person is saved and their page says the email could not be sent, next to the panel to send it again. The same message when sending again fails; nothing is lost and trying again is safe.

**Checks (staging):**
1. The person invited before the mail password was set: open their page under Staff, correct the address if needed, *Send the invitation again*: the email arrives, and its link sets up the account.
2. Send it twice: the first email's link no longer works, the second does.
3. Once the person has set up their account, the panel is gone.

## 50. Forty-sixth update (2026-11-05): emails no longer refused as spam
**Database: no.** Copy **Control**, **Platform API**, **Operations Web** and **Operations API** (every site that sends email). No setting.

The hosting provider's answer (2026-11-05) to emails bounced with "550 This message cannot be delivered as it was marked as spam": the messages had no Message-ID header, and the HTML carried hidden text.

- **Message-ID:** the mail library Vixly uses (.NET's System.Net.Mail) never writes one. Every email now gets its own, at the sender's domain (`<…@vixly.ltd>`).
- **No hidden text:** every email carried an invisible inbox-preview line (a `display:none` block). It is gone; mail programs show the first lines of the email instead.
- **White text only on cells that carry their colour as `bgcolor`** (the header with the company's name; the button already did): a colour set only in a style reads as white on white to spam filters (SpamAssassin `HTML_FONT_LOW_CONTRAST`, found by the TechOS team on the same provider).
- **Scored with SpamAssassin** on the exact messages the senders write: before, `MISSING_MID` and `T_KAM_HTML_FONT_INVALID`; after, no hits.
- Applies to every email of Control and Operations: invitations, password resets, invoices, reminders, customer notices.

**Checks (staging):**
1. Send an invitation to a Hotmail or Outlook address: it arrives, with no bounce in the sending mailbox.
2. In that email, *View source* (or *Show original*): one `Message-ID:` line ending in `@vixly.ltd>`.
3. SmarterASP panel → Emails → vixly.ltd → View Logs → *Sending Spam Block*: no new line for it.

**DKIM for vixly.ltd (owner, in the mail panel and Cloudflare):** sign in to webmail as `postmaster@vixly.ltd` → domain settings → *Email Signing*: if it shows no key, Delete then Enable, then *View Record*, and add that TXT (`<selector>._domainkey.vixly.ltd`) in Cloudflare. The next DMARC report should then show `dkim pass`.

## 51. Forty-seventh update (2026-11-05): freight collect paid at the destination; a shipment from the customer page opens
**Database: no.** Copy **Operations Web** and **Operations API**. No setting.

Owner, 2026-11-05, on production: a freight-collect invoice (*Freight collect: to pay at the destination*) asked for a cash drawer at the **origin**, and a shipment clicked on the customer page gave a blank *404*.

- **Freight collect is paid where it is collected.** An invoice marked *pay at the destination* is now found, opened and paid at its shipment's destination warehouse (Les Cayes), by the cashiers there, with cash into their drawer there. The payment, its drawer, card charges, refunds and the customer screen all count at that warehouse; the invoice itself still belongs to the origin (sales reports unchanged). The origin's cashier no longer takes it; to take it at the origin, switch the shipment back to *paid here* first (allowed until a parcel has left).
- **A shipment on the customer page always opens.** The customer page lists a customer's shipments at the warehouses a person may see, origin or destination; the shipment page accepted the origin only, so destination staff (Les Cayes) got a 404. It now opens for staff of either.

**Checks (production or staging):**
1. Cashier at Les Cayes, drawer open there: find the collect invoice by its number, take cash: paid, and the drawer's expected amount grows by it.
2. The pickup counter then releases the shipment.
3. Customer page → a shipment going to Les Cayes, as Les Cayes staff: the shipment page opens.

**One-off:** `build/scripts/sql/one-off/2026-11-05-remove-test-cash-drawer.sql` removes a test drawer (open, nothing taken) at HT-CAY. Run it once as it is to see the drawer, then with `@Delete = 1`.

## 52. Forty-eighth update (2026-11-05): the pickup counter finds one person, never a list
**Database: no.** Copy **Operations Web** and **Operations API**. No setting.

Owner, 2026-11-05: "I don't like that the pickup counter list all the package available for pickup, it is a security risk."

- **Opens empty.** No list of everyone with a package waiting.
- **Found by a full phone number:** the recipient's, the sender's (the customer who shipped it) or the person named to collect. At least 8 digits (Haiti's full local number), with or without +509, spaces or dashes. The shipment number and the tracking number (typed or scanned) still open their shipment.
- **No search by name or part of a number:** "Pierre" or "7111111" says to enter the full phone number.
- **Recorded and limited:** each phone search goes in the activity history (who, when, the warehouse, how many found, and only the number's last 4 digits), and counts toward the same hourly limit as customer lookups (120). Staff with the company's customer list are not limited, as for customer lookups.
- **Clear · next customer** empties the page for the next person.
- The dashboard still counts the shipments waiting, with no names.

**Checks:**
1. Open *Pickup counter*: nothing listed.
2. Enter the recipient's full phone: only that person's shipments ready here; the sender's phone finds them too.
3. Enter a name or 7 digits: the message asks for the full phone number.

## 53. Forty-ninth update (2026-11-05): hub bundles, sorted and sent on from the hub
**Database: yes.** Run the global script `build/scripts/sql/vixly-v4-database.sql` (migration `HubBundles`: new columns only, nothing removed; every existing bundle stays a destination bundle). Copy **Operations Web** and **Operations API**. No setting.

Owner, 2026-11-05: "add a service area for each hub … this should prevent human routing error." Design: `docs/operations/HUB-BUNDLES-DESIGN-2026-11-05.md` (H-1 to H-15, owner's answers in section 7).

- **Hubs and towns (H-1).** *Served through* now offers only a hub served through nobody, and a hub itself cannot name one. A hub keeps its hub role while towns are served through it. At the end of the global script, a new check lists any warehouse still served through a non-hub (no rows: nothing to fix). Nothing is changed by the script.
- **Hub bundles (H-3 to H-7).** *Bundles → New bundle → Destination* adds *Hub areas* ("CAY · Les Cayes area"), at a warehouse that receives packages. A hub bundle takes parcels booked to the hub or a town served through it, and **closed** bundles for those towns. Anything else is refused with the town and its hub named: *"Refused: this goes to Gonaïves, served through Cap-Haïtien."* One level only; a repack box for a town goes into that town's bundle first. A bundle inside can be taken out while the hub bundle is open.
- **Dispatch (H-8).** Only the hub bundle goes on the dispatch (to the hub, which can now be a dispatch destination even when nobody collects there). A bundle inside never goes on a dispatch of its own before it reaches the hub. Manifests list what rides inside, each line naming its small bundle.
- **At the hub (H-9, H-12).** The hub bundle opens on its first scan. A parcel for the hub arrives and becomes ready as usual. A parcel for a town is *in transit at* the hub; a bundle for a town is received closed. Both wait on **To forward**. Customs at the hub covers them. *Finish receiving* lists a missing small bundle as one line.
- **To forward (H-10), new page `/staff/forward`** (menu: Warehouse operations, after Bundles; bundle rights at the hub). By town and service: the bundles to put on a dispatch, and the parcels to bundle, with *Start a bundle for {town}*. A parcel always goes on in a bundle (answer 2). Held parcels show *Held* and wait.
- **Customer (H-11):** *In transit at Les Cayes*, then *Arrived* and *Ready* at the town; never "arrived" at the hub unless the hub is the destination.
- **Labels (H-14):** a hub bundle's label says *HUB AREA*; a town's bundle shows the town's name under its code.
- Help: new *Hub bundles* and *Forwarding from a hub*; *Branches and warehouses* has the *Served through* step.

**Checks (staging):**
1. Global script: the last checks say *UP TO DATE* for ops (`20261106000918_HubBundles`); the served-through check has no rows.
2. *Locations*: a town's *Served through* offers only hubs.
3. FLL: open a *Les Cayes area* bundle. Scan a Gonaïves parcel: refused, naming Cap-Haïtien. Scan a Jérémie parcel, a Les Cayes parcel, and a closed Miragoâne bundle: accepted.
4. Close it, dispatch it to Les Cayes. At Les Cayes, *Arrivals*: scan the hub bundle, then each item: *received and ready*, *goes on to its town*, *received closed*.
5. *To forward*: the Jérémie parcel and the Miragoâne bundle wait. Bundle the parcel for Jérémie, dispatch both on; at each town the parcel arrives and is ready.

## 54. Fiftieth update (2026-11-05): company shipments, priced then cleared as company use
**Database: yes.** Run the global script (migration `CompanyShipments`: new columns and one index, nothing removed). Copy **Operations Web** and **Operations API**. No setting.

Owner, 2026-11-05: "galeo is sending a router for its hub, the package is sent under the manager's name but we cannot charge him for that." Design: `docs/operations/COMPANY-SHIPMENTS-DESIGN-2026-11-05.md` (C-1 to C-9).

- **Two new rights (Roles, *Company shipments*):** *Send company shipments at the counter* (per warehouse) and *Approve company use* (company-wide only). The Administrator role has both; give *Send* to whoever ships for the company.
- **Customer drop-off → Company shipment.** Opens the company's own account, named after the company and made the first time. It cannot sign in, receives no email, and never shows in the customer list, a customer lookup, the company API or the new-customer counts. Its customer page does not open, and it cannot be changed, suspended, banned or closed.
- **Priced, then cleared.** The shipment is entered and invoiced normally (customs need real values), with no insurance, supplies or freight collect. On the counter page, *Company use* takes a reason and *Request company use*; the cashier button is not shown. Until approved, it waits like an unpaid shipment.
- **Someone else approves (C-5)** in *Credits to approve* (now also in the menu): only a person with *Approve company use* for the whole company, never the one who made the shipment or asked. Approved, the invoice is credited in full (a credit note *Company use*), nothing is owed, the tracking number is given and it moves like a paid shipment. Recorded in the activity history.
- **Reports (C-7):** *Sales*, *Receivables*, *Top customers* and *Inactive customers* leave company shipments out. New *Company shipments* report (Finance): one line each with reason, who asked → who approved, parcels, the value priced and its carrier cost. Company shipments still count toward the plan's monthly shipments (C-8).

**Checks (staging):**
1. Roles: give *Approve company use* (company-wide) to a second person.
2. Customer drop-off → *Company shipment*: the company account opens. Create a shipment to Les Cayes, add its parcel; no cashier button.
3. *Request company use* with a reason. As yourself, *Credits to approve* refuses your own shipment. As the approver, approve it: the counter page says *Cleared as company use*, the shipment has a tracking number and can be bundled.
4. *Reports → Company shipments* lists it; *Sales* does not.

## 55. Fifty-first update (2026-11-05): employee discounts by level, within a monthly cap
**Database: yes.** Run the global script (migration `EmployeeDiscounts`: two new tables, new invoice columns, one setting column, nothing removed; the setting starts off). Copy **Operations Web** and **Operations API**. No setting in web.config.

Owner, 2026-11-05: "offer leveled discount to our employees too for their personal shipments … a settings that only administrator decides on". Design: `docs/operations/EMPLOYEE-DISCOUNTS-DESIGN-2026-11-05.md` (E-1 to E-10).

- **A new right (Roles, *Employee discounts*):** *Manage employee discounts*, company-wide only; the Administrator role has it. Nobody else sees the page, its menu item or its report.
- **Settings → Employee discounts:** switch it on; make levels (name, percent, monthly cap in the company's currency); give an employee a level for their own customer account by its code; take it back; retire a level. Nobody gives or changes their own level, and every change is in the activity history.
- **What it covers (E-5, E-6):** on the employee's own account as sender, the freight and the company's own fees get the level's percent off, never taxes, insurance, destination charges or supplies, up to the month's cap; the rest is at the normal price. The invoice page and its PDF say *Employee discount, Level (n%)*, and *up to the month's cap* when it stopped. Issued invoices never change.
- **Separation (E-7, E-8):** an employee cannot start a shipment, add a parcel or take a payment on their own account: a colleague serves them. A suspended or removed employee gets no discount.
- **Other prices (E-10):** a customer card or a special price on the shipment stands, and the employee discount is not added.
- **Report (E-9):** *Employee discounts* (administrators only): per employee and month, the invoices with a discount, the discount given and the level's cap.

**Checks (staging):**
1. Global script: the last checks say *UP TO DATE* for ops (`20261106014202_EmployeeDiscounts`).
2. Settings → *Employee discounts*: switch it on, add a level *Staff*, 20%, cap 10.
3. Give the level to a second staff member, with the code of their own customer account. Try giving it to yourself: refused.
4. As that staff member, open their own account at *Customer drop-off* and start a shipment: refused. As yourself, create it: the invoice shows the employee discount; a second shipment the same month stops at the cap.
5. *Reports → Employee discounts* lists them.

## 56. Fifty-second update (2026-11-05): a hub's Served through is greyed; the pickup counter offers only where shipments end
**Database: no.** Copy **Operations Web** and **Operations API**. No setting.

- **Warehouse page (owner, 2026-11-05):** while **Hub (gateway)** is ticked, **Served through** is greyed on *No hub (direct)* and its hint says a hub is served through nobody; untick it and the field comes back. The save keeps the same rule (H-1).
- **Pickup counter (owner, 2026-11-05):** the warehouse choice lists only the warehouses where shipments end (a pickup point, or one that delivers to homes and keeps what it could not deliver), never an origin office or a hub. It still lists only those where the person may release parcels, and it does not show at all when there is one. A person with none is told that none of their warehouses is a pickup point or delivers to homes. Parcels are released only at the warehouse where they are ready; nothing is handed over for another warehouse.

**Checks (staging):**
1. Locations → a hub: **Served through** is greyed. Untick *Hub (gateway)*: it can be chosen again (don't save).
2. *Pickup counter* as the owner: no Lima, Miami or other origin office in the list; with one pickup point, no list at all.

## 57. Fifty-third update (2026-11-06): training data on staging
**Database: no.** Copy **Operations Web**, **Operations API** and **Platform API** (the company answer Operations reads gains one field). No setting. Production shows nothing new: the page answers "not found" there and the loader is not even registered.

Owner, 2026-11-06: "populate staging with mockup data for harbour demo logistics … for staff training"; "no area without data so everybody get data to train on". Design: `docs/operations/TRAINING-DATA-DESIGN-2026-11-06.md`. Trainer's sheet: `docs/operations/TRAINING-DATA-TRAINER-SHEET.md`.

- **Who and where:** only on staging, only for a company Control tags `training`, only for its administrators (company-wide settings and role-permission rights).
- **Settings → Training data:** *Load training data* on an empty company; *Reset training data* (type the company's address) at the end of each training. One run at a time; it takes about a minute.
- **What it loads:** the real routes (Fort Lauderdale, the Les Cayes hub, Jérémie run by a partner, Miragoâne with home delivery; Cap-Haïtien and Gonaïves), every setting the areas use, ten fictional staff (no password anyone knows) and 25 fictional customers, then four weeks of work dated day by day: about 50 shipments, three hub bundles end to end, a flight in the air and one landed this morning, parcels to forward, pickups, two delivery runs, credits, company shipments, an employee discount at its cap, supplies, quotes, tickets and bills.
- **Portal practice:** three fictional customers can sign in to the customer portal; their passwords are shown once on the page after each load or reset.
- **Nothing leaves:** emails end in `.invalid` (never sent); phone numbers are in the 555-0100 range reserved for fiction.
- **Reset keeps** the company, the trainees' staff accounts, roles and rights, its brand and site, branches and warehouses; it clears everything else of that company only, in one transaction.

**Checks (staging):**
1. Control → Harbour Demo Logistics → tags: add `training`.
2. Operations as its Owner: *Settings → Training data* appears. *Load training data*, wait a minute, *Refresh*: "Loaded … 25 customers, … shipments" and the three portal sign-ins (write them down).
3. Open the desks with the trainer's sheet: the counter, the cashier's payments to verify, arrivals at Les Cayes, To forward, Miragoâne's delivery run, the inspection queue.
4. *Reset training data* with `hdl`: the same start again, new portal passwords, the trainees' accounts still there.
5. Production: `/staff/settings/training-data` answers "not found".

## 58. Fifty-fourth update (2026-11-06): the prices page rebuilt
**Database: no.** Copy **Operations Web**. No setting.

Owner, 2026-11-06: the prices page's price lists had come apart (labels, fields and dates in mismatched columns). Rebuilt and better organised; nothing changes in what is saved.

- **Each price list** is one line: service, route, whose prices, customs, *On the website* or *Not in use*, and today's first price. Opened, it shows its prices over time as one table: status (scheduled, current), start, the bands one per line, minimum, service and consolidation fees; earlier prices fold away under *Earlier prices*.
- **Change prices** opens the form in three groups: the bands (with *Add a band*), the fees per shipment (and the flat prices on Ground, the item prices on Ocean), and *When and customs*; then *In use*, *Publish on the public website*, *Save*.
- **Add a price list** has the same groups, after *Service and route* and *Whose prices*.
- Its own small stylesheet (`ops-prices.css`), so the shared editor layout cannot pull it apart again; light and dark themes and phones checked.

**Checks (staging):** Prices → Air: open a price list, its table of prices, *Change prices*, schedule a new price from a later date, then *Remove* it; *Add a price list* for a customer code.

## 59. Fifty-fifth update (2026-11-06): Require MFA is the same for everyone
**Database: no.** Copy **Operations Web**, **Operations API** and **Platform Web** (Control, same rule). No setting.

Owner, 2026-11-06: "If I disable mfa it only gets disable for future users it remains enable for current users … I want if MFA is enable it is for everyone, current users and future users". It was by design: Yes asked only the Owner and Administrators (other staff only with the box *every staff member*), and No only stopped asking people to *set up* an app; whoever had one was still asked for its code. Now one switch decides for everybody.

- **Require MFA = Yes:** every staff member, the Owner and Administrators included, uses an authenticator app at sign-in and to confirm sensitive actions. Whoever has none sets one up at the next sign-in. The badge or PIN daily check uses the app; someone with none signs in fully first.
- **Require MFA = No:** nobody is asked for a code, also people who set up an app: sign-in, the daily check and *Confirm* use the password. Their app stays saved, ready if Yes comes back.
- **The box *every staff member*** is gone (Yes now means everyone). Its saved value is left in the database, unused.
- **Unchanged:** a device used from another country than its own is still blocked; only the Owner or an Administrator changes the setting, after confirming.
- **Control** follows the same rule: with No, people who set up an app or a passkey sign in and confirm with the password too.
- **When it applies:** at each person's next sign-in; confirming sensitive actions follows at once. To apply it now, use *Sign out everywhere* on a staff member, or ask people to sign out and in again.

**Checks (staging):**
1. Settings → Security: only *Require MFA* Yes/No and its hint.
2. Yes: sign in as a clerk with no app: the app set-up opens. Sign in as someone with an app: the code is asked.
3. No: sign in as someone with an app: straight in with the password; *Confirm* (for example on Devices) asks for the password.
4. Control → Sign-in security → No: an admin with an app signs in with the password alone.

## 60. Fifty-sixth update (2026-11-06): claims, Cancel on prices, ticket settings by right, a ticket for a caller
**Database: yes** (one new table, `ops.Claims`, and five claim settings on `ops.TenantSettings`): run the global script `build/scripts/sql/vixly-v4-database.sql`. Copy **Operations Web** and **Operations API**. No setting.

Owner, 2026-11-06: "the only miss is the cancel button…"; "when managers are told looks like a settings… not visible to people without the right permission"; "Agent should be able to create a ticket for staff on behalf of the customer"; "Claim processing module".

- **Prices:** *Change prices* has **Cancel**: it puts the fields back, drops added bands and closes the panel, leaving the *Change prices* button.
- **Tickets:** *When managers are told* shows only to people who may change the company's settings (company-wide); everyone else sees only the tickets.
- **Support calls:** once the caller's phone matched, the agent can open **A ticket for this caller** with no shipment or package found (a package not received yet, a question about the account), with the caller's reference kept as said. The agent still sees nothing more of the account.
- **Claims** (Slice 5B step 2, the approved design of 2026-10-19), menu *Support → Claims*:
  - Open a claim by your tracking number, the shipment number or a parcel's number, for the customer or as the company's own; one per shipment and kind; a claim after the company's deadline is accepted and marked *Late*.
  - The case: what is known of the parcels beside the files added (PDF, PNG, JPEG), the cover found (certificate and policy, or the liability terms and their limit), who was responsible (suggested: the carrier when a parcel was received damaged), the reserve, *Waiting for the customer*, *Under review*, *Filed with the insurer*.
  - The decision (in full, in part, denied; deductible, depreciation or limit; the reason the customer sees) and the settlement (credit on account, refund, other; recorded, the money goes through Finance). Above the company's approval amount, or with none set, someone with *Approve claim settlements* approves first.
  - What the company claims back: proposed from what is known (the customer's cover, the company's insurer, the carrier) or added by hand, with the notice deadline (the earliest shows at the top), what was received, and whether the insurer pursues it itself. *Paid to the customer*, *Recovered*, *Left on the company*.
  - Messages to the customer and internal notes; every step in the history. Close when nothing is left.
  - **Insurance → Claim settings** (whoever manages insurance): the amount a handler settles alone (changing it asks for a fresh confirmation) and the days to claim each kind.
  - Rights: *Handle claims* (per warehouse) and *Approve claim settlements* (company-wide). Administrators hold both; new companies' *Customer service* role gets *Handle claims*; **existing companies: give it to the people who handle claims** (Staff → Roles).
  - Part of the plan's insurance module (Vixly Lite does not have it).
  - Training data (staging): three claims, one under review, one waiting for approval, one closed.
- **Not in this update (step 3 of the design):** claims on the customer portal (customers opening and following their claims), the declaration file to the insurer, and the claims reports. Messages written to the customer are kept for the portal; nobody is emailed yet.

**Checks (staging):**
1. Prices → open a price list → *Change prices* → change a field, *Add a band*, then **Cancel**: the panel closes; opened again, the old values.
2. Tickets as a clerk with parcels only: no *When managers are told*. As the Owner: there.
3. Support calls as an agent: a caller's phone, then a carrier number that is not found: *A ticket for this caller* → the ticket shows in Tickets under its topic.
4. Run the global script. Roles → give *Handle claims* to a test role. Claims → open one on a staging shipment, assess, decide above the amount, approve as the Owner, settle, add a recovery, mark it paid, close.
5. Insurance → *Claim settings*: set 50, save (confirm when asked).

## 61. Fifty-seventh update (2026-11-06): training data: a code clash explained, and no more random stops
**Database: no.** Copy **Operations Web**. No setting. Staging only (training data).

Owner, 2026-11-06: the load on Harbour Demo Logistics stopped with "ops.locations.code_taken". The company's own branch was coded CAY, the code the training data needs for its Les Cayes warehouse (branches and warehouses share one list of codes).

- Before each branch and warehouse, the load checks that the company's own locations do not hold the code under the other kind. If one does, it stops there and says so in words: "Stopped at warehouse CAY: One of your own branches or warehouses already uses this code (…). Change its code in Locations, then load again."
- Any other stop now shows its text instead of a bare code.
- An unexpected error names the story's own step and line (for example "OperationsTrainingStory.CompanyShipmentAsync, line 817 (…)"), not the database helper it went through (package 248).
- **The load stopped at random (found on staging, 2026-11-06):** every counter parcel has the company's random inspection chance (5% by default). A parcel set aside holds its shipment, so the shipment had no invoice and the story stopped ("Sequence contains no elements"). With about 40 counter parcels, most loads met one. The share is now 0 while the story runs and given back at the end (the company's own share, or 5% when it had none), so trainees still meet random inspections afterwards.
- **The reset was refused by the database (found on staging, 2026-11-06):** "The DELETE permission was denied on the object 'AuditEntries'". The global script makes the activity history, the tracking events and the warehouse receipts append-only for the Operations app login, so nothing can erase them; the reset clears a training company completely, those rows included. For now (owner's choice, option 2): `build/scripts/sql/one-off/2026-11-06-staging-allow-training-reset.sql` lifts the delete ban on staging only (it refuses the production database; changing a row stays banned; `@Mode = 'restore'` puts the ban back). The next run of the global script puts the ban back by itself. The lasting fix (option 1, once this works): a staging-only login used by the reset alone.

**Check (staging):**
1. On Harbour Demo Logistics, change the branch code CAY (Locations) to CAYOFF.
2. In SSMS on the **staging** database, run `2026-11-06-staging-allow-training-reset.sql` once as it is (it shows the bans), then with `@Mode = 'allow'`.
3. *Reset training data* (type `hdl`): it finishes. *Inspection → Setup* shows the random share at 5%.

## 62. Fifty-eighth update (2026-11-06): the training reset's own login; staff screen-reader text
**Database: no** (nothing in the global script). Copy **Operations Web**. **Staging only:** one new optional setting, `ConnectionStrings__OperationsTrainingReset`.

Owner, 2026-11-06: "keep access to the db as limited as possible to other person is a security safeguard. Let's build option 1 as it is just a setting that we enable which allow data to be reset without having someone near the db."

- **The reset's own login (option 1):** *Reset training data* now uses a login made for it alone, `vixly_training_reset`, with SELECT and DELETE on the `ops` schema and nothing else: it cannot add or change a row, and it cannot see Control's or the portal's data. The site's own login keeps every ban, exactly as on production. The reset checks the login points to the site's own database before touching anything.
- **When something is missing, it says so in words:** no login set (and the history protected): "Ask the person who manages the server to set the reset login…"; a login that cannot connect, one for another database, or one without the rights: each its own message. Nothing is removed in those cases.
- `2026-11-06-staging-allow-training-reset.sql` (section 61) stays as the backup.
- **Staff pages, screen-reader text:** the *Payments to verify* badge read "2 2 waiting". No staff stylesheet defined the class that hides text kept for screen readers (only Control's did), used in 39 places. One rule added to `ops-editor.css` (merged into the front-end team's version of the day, `?v=20261106-4`).

**To do once (staging, by the person who manages the server):**
1. In SSMS, on the **staging** database (the `Database=` of the staging Operations Web connection string), run `build/scripts/sql/one-off/2026-11-06-staging-training-reset-login.sql` with a password of 20 characters or more typed in `@Password` (do not save it in the file). It prints the connection string to use.
2. On the staging Operations Web site, add the environment variable `ConnectionStrings__OperationsTrainingReset` with that connection string and the password, as the site's other secrets (never in `web.config`). Recycle the site.
3. Optional, to make staging match production again: run `2026-11-06-staging-allow-training-reset.sql` with `@Mode = 'restore'`.

**Checks (staging):**
1. *Reset training data* (type `hdl`): it finishes, as before, with nobody near the database (after step 3 too).
2. The *Payments to verify* badge in the menu shows only the number.


## 63. Fifty-ninth update (2026-11-07): the pickup counter has no warehouse to choose
**Database: no.** Copy **Operations Web**. No setting.

Owner, 2026-11-07: the list of warehouses "was irrelevant since a pickup clerk can only deliver packages under its custody". And: *Clear · next customer* "should be visible only when the clerk is processing a pickup".

- **No warehouse list.** The search looks at every pickup counter the person serves at once (for a clerk, their own warehouse). Rights are unchanged: the Owner and administrators keep the counter everywhere.
- **Where it is ready:** for someone who serves more than one counter (the Owner, a manager), each shipment found shows a *Warehouse* column with where its parcels are ready, and opens at that warehouse. A clerk with one counter sees no such column.
- **Recorded:** a phone search records the warehouses searched (their codes), as before only the number's last 4 digits.
- **Clear · next customer** shows only once a search was made, and on the shipment's page (where the pickup is done) in place of *Back to the counter*.

**Checks:**
1. *Pickup counter*: no warehouse list, no *Clear*. Search a phone: *Clear · next customer* appears. Open a shipment: *Clear · next customer* at the top, no *Back to the counter*.
2. As the Owner, with packages ready at two destination warehouses: one search finds both, with the *Warehouse* column; each opens at its own warehouse.
3. As a clerk given the counter at one warehouse: no *Warehouse* column; a shipment ready at another warehouse is not found.

## 64. Sixtieth update (2026-11-07): the company website's locations, two per row
**Database: no.** Copy **Operations Web** (company websites). No setting.

Owner, 2026-11-07: *Our locations* "is supposed to be a two columns" layout. With one country per column (2026-10-25), Haiti's seven locations ran down the left while the United States' two left the right column empty.

- Each country now takes the full width, with its locations **two per row** (one per row on a phone). No empty half page, whatever each country holds.
- The stylesheet's version changes (`tenant-site.css?v=20261107-1`), so browsers fetch it again.

**Check:** open a company's website, *Our locations*: Haiti two per row, then the United States below, two per row; on a phone one per row, no sideways scroll.

## 65. Sixty-first update (2026-11-07): a release version, and stylesheets that refresh by themselves
*Delivered together with section 66 as package 259: the version on the sites is 4.0.259.*

**Database: no.** Copy **every site**: Control, Platform API, Operations Web, Operations API, Customer Web, Public Web (the version is built into each). No setting.

Owner, 2026-11-07: "Do we have versioning sequence?" … "I want both."

- **Release version 4.0.258.** Every site is built with the version of the package that delivered it (`<Version>` in `Directory.Build.props`, raised by one with every package from now on). It shows:
  - on `/health/live` of every site: `Healthy 4.0.258` (still starts with *Healthy*, so an uptime monitor's keyword check keeps working);
  - at the bottom of the staff menu (Operations) and of the Control sidebar: *Version 4.0.258*.
  - Never on a company's website or the customer portal.
- **Stylesheets and scripts refresh by themselves.** Their addresses carried a date typed by hand (`ops-editor.css?v=20261106-4`), and a change was only seen after someone remembered to raise it. Each address now carries a fingerprint of the file's content (`ops-editor.css?v=3fa94c1b0e27`), computed by the site: a changed file gets a new address, the same file keeps it. 88 addresses in 32 pages (staff pages, sign-in, company websites, customer screens, the customer portal and Control's sign-in pages), including about ten that had no version at all. Control's own pages already did this (`@Assets`); two dates typed on top of it are removed.
- **For the front-end team:** never type `?v=` again. Write `href="@AssetUrl.Url("/css/my-file.css")"` (Operations Web and Customer Web: `AssetUrl` is available on every page through `_Imports.razor`; Control's sign-in shell has its own `@inject`), or `@Assets["css/my-file.css"]` in Control's App.

**Checks:**
1. `https://<site>/health/live` on each site: `Healthy 4.0.258`.
2. Staff menu and Control sidebar, at the bottom: *Version 4.0.258*.
3. Any staff page, view the source: the stylesheets end with `?v=` and 12 letters and digits, no date. Change a stylesheet, reload: its address changes.
4. A company website and the customer portal: no version shown.

## 66. Sixty-second update (2026-11-07): reports for warehouse and branch managers
**Database: no.** Copy **Operations Web**. No setting. Release version **4.0.259** (copy every site for the footers and `/health/live` to show it).

Owner, 2026-11-07: "we don't have reports on delivery, arrivals both global and selective… which reports we need… from a warehouse manager and branch manager standpoint." Design: `docs/operations/MANAGER-REPORTS-DESIGN-2026-11-07.md`. The rule: [who sees what](../../docs/operations/WHO-SEES-WHAT-2026-11-07.md), where you work is what you see.

Every report below shows only the warehouses the person covers with the operations reports right: their own warehouse, every warehouse of their branch, or the whole company. Pick one warehouse, or all of yours.

- **Arrivals** (new): one line per dispatch received (date, warehouse, number): parcels expected, received, missing, extra, still open, and hours from arrival to ready (median). *By: Warehouse* gives one line per warehouse.
- **Pickups** (new): parcels made ready and collected per day (or *By: Warehouse*), storage billed (finance right only), and the parcels **waiting now** by days waited: 0–7, 8–14, 15–30, over 30 (per warehouse, and in the totals).
- **Pickup releases** (new): each release: when, where, the shipment, who collected (the name recorded) and the staff member who released, parcels, code checked.
- **Deliveries** (new): per driver (or *By: Warehouse*, or by day): routes, stops, delivered, failed, **first try %**, cash collected, handed in and not handed in (finance right only).
- **Failed deliveries** (new): failed stops by the reason the driver chose.
- **Warehouse activity**: new cut *By: Warehouse*, one line per warehouse side by side.
- Export (CSV, Excel) and scheduled emails work for all of them; the export's first column now says *Item* when the lines are not days.

**Found while building (not fixed yet, see the report):** the steps recorded at the destination (departed, arrived, ready, picked up, delivered, delivery failed) carry no warehouse code, so *Warehouse activity* has shown 0 in those six columns and *Days in the warehouse* has had nothing to show. The new reports do not depend on it (they read the dispatch, the parcels' ready date, the releases and the routes), so they are right for the past too.

**Checks:**
1. Reports → *Arrivals*: last week's dispatches at your warehouse, with what was missing or extra.
2. *Pickups* → *By: Warehouse*: today's waiting parcels by age.
3. *Pickup releases*: each release with the clerk's name.
4. *Deliveries*: one line per driver; *Failed deliveries*: the reasons.
5. As someone given the reports right at one warehouse: only that warehouse appears in every report.

## 67. Sixty-third update (2026-11-08): every step names its warehouse
**Database: no.** Copy **Operations Web** and **Operations API**. No setting. Release version **4.0.260** (copy every site for the footers and `/health/live` to show it).

Owner, 2026-11-08: "We ought to fix the bug. Since we plan to build Vixly BI."

Found while building section 66: the steps recorded at the destination carried no warehouse code, so *Warehouse activity* showed 0 for departed, arrived, ready, picked up, delivered and delivery failed, and *Days in the warehouse* had nothing to show. From this update, each of these steps records the warehouse it happened at:

- **Departed:** the dispatch's origin warehouse.
- **At the destination:** bundle arrived and opened, parcel arrived, ready, customs, arrival finished: the receiving warehouse.
- **Pickup:** picked up, at the counter's warehouse.
- **Home delivery:** out for delivery, delivered, delivery failed, back to waiting or returning after the last try: the route's warehouse. Returned to sender: the warehouse returning it.
- In transit, arrived in the country and events added by hand have no single warehouse and stay without one.

**Before this update:** the steps already recorded cannot be corrected (the tracking history is append-only, on purpose). *Warehouse activity* and *Days in the warehouse* are right from the day this update is copied; the new reports of section 66 never depended on it.

**Checks:**
1. Receive an arrival at a destination, make a parcel ready, release it at the counter.
2. Reports → *Warehouse activity* → *By: Warehouse*: that warehouse counts arrived, ready and picked up.
3. Depart a dispatch: the origin counts departed; *Days in the warehouse* lists the origin.

## 68. Sixty-fourth update (2026-11-08): Deployed versions in Control
**Database: no.** Copy **Control** (and every site you copy shows its own version, 4.0.261 for those copied now). **Settings:** two new entries in Control's `appsettings.json` (already in the file, nothing to type): `PlatformSites:PlatformApiUrl` and `PlatformSites:OperationsApiUrl`.

Owner, 2026-11-08: "I also need to know public site version too since they are not deployed together, sometime operations get deploy while control and public don't."

- **Control → System → Deployed versions** (`/versions`, Vixly IT with the Jobs right): one line per site with the version it runs, as each site was built with the version of the package that delivered it:
  - Control (itself), Platform API, Operations Web, Operations API, the customer portal and the public site;
  - *Up to date*, *Behind* (older than the newest), *No version yet* (copied before 4.0.259), *No answer*, or *Address not set*;
  - *Ask again* asks every site once more.
- **Where it asks:** each site's `/health/live`. The APIs at the two new settings, the public site at `PlatformHosting:PublicBaseUrl`, Operations Web and the portal at the first active company's address (they only answer on a company address). Nothing about the company is shown.
- A site behind the newest still needs the release notes sections after its version.

**Checks:**
1. Copy Control. *Deployed versions*: Control shows 4.0.261; the others show what they run.
2. A site not yet copied since section 65 shows *No version yet*.
3. Copy Operations Web: *Ask again*: it shows 4.0.261.

## 69. Sixty-fifth update (2026-11-08): a stopped site no longer stops Control; no more false stops in Visual Studio
**Database: no.** Copy **Control**. Copy the other sites when you next copy them (they share the call timing fix; nothing changes for them on screen). Version 4.0.262. **Settings:** Control's `appsettings.Development.json` now has the local addresses of the two APIs; nothing to change on the servers.

Owner, 2026-11-08: "if a program is not running this crashed the app, I think you should prevent a non running app to crash control." And the `TaskCanceledException` at `VixlyCallTimingHandler.cs` line 31 that kept coming up.

- **The exception at `VixlyCallTimingHandler`:** a cancelled or failed outgoing call passes back through the call timing handler, and Visual Studio stopped there as if nobody handled it. The caller does handle it. The handler is now marked as framework plumbing, so Visual Studio stops only on real unhandled errors. Production never saw it.
- **Deployed versions:**
  - the page shows at once, then fills in; it no longer waits for the sites before it appears;
  - each site has 3 seconds to answer (was 8), all asked at the same time, so the page is complete within about 3 seconds;
  - a site that is stopped, never answers or has a broken address shows *No answer* on its own line; the other lines still show;
  - on your own computer Control now asks your local sites (`https://localhost:7402` and `https://localhost:7405`), not the live servers.

**Checks:**
1. In Visual Studio, start Control with one of the other sites stopped. Open *Deployed versions*: the page appears straight away; within about 3 seconds the stopped site shows *No answer*, the rest their version. Visual Studio does not stop.
2. Start the stopped site, *Ask again*: it shows its version.
3. On the server, Control shows 4.0.262.

## 70. Sixty-sixth update (2026-11-08): Deployed versions on your own computer; Visual Studio stops for good
**Database: no.** Copy **Control**; the other sites when you next copy them. Version 4.0.263. **Settings:** none.

Owner, 2026-11-08: Visual Studio stopped again at `VixlyCallTimingHandler` with "No such host is known. (northwind-freight.localhost:7404)" when opening *Deployed versions*.

- **On your computer, Operations Web and the portal now answer.** Windows does not know names such as `northwind-freight.localhost`, although browsers do. Control now asks `localhost:7404` and tells the site which company address it means. Live addresses are asked as before.
- **The call timing handler no longer waits on the call:** it hands the call straight back and adds its time when the call ends. A call that fails is no longer seen by Visual Studio as an error in our code, so it cannot stop there any more (section 69 only marked it; that was not enough for every case). Timing is counted as before, failed calls included.
- The trace sent said line 38: that was still the build from before section 69. Rebuild the whole solution before testing.

**Checks:**
1. Rebuild in Visual Studio, start Control and Operations Web. *Deployed versions*: Operations Web and the customer portal show 4.0.263, not *No answer*.
2. Stop Operations Web, *Ask again*: it shows *No answer*; Visual Studio does not stop.

## 71. Sixty-seventh update (2026-11-08): app review, first-device form checked
**Database: no.** Copy **Operations Web**. Version 4.0.264. **Settings:** none.

Owner, 2026-11-08: "review the application for bugs, security problem and anything that could make the app unstable. Fix them and always report your findings and fixes in the directory."

The review is in `docs/reviews/` (one file per review, listed in its README). It found three faults: sections 69 and 70 (deployed versions, Visual Studio stops) and this one.

- **"Email me the link for this computer"** (`/setup/first-device`, the last setup step) did not check the form token, so another website could make a signed-in person's browser ask for the link. The link only ever goes to the person's own email, so the risk was low. It is now checked like every staff form; without the token the answer is 400 and nothing is sent.

**Checks:**
1. A new company's owner, at the last setup step: *Email me the link for this computer* still sends the link.

## 72. Sixty-eighth update (2026-11-08): the three items left by the review
**Database: no.** Copy **Operations Web**, **Control** and the **customer portal**. Version 4.0.265. **Settings:** none.

Owner, 2026-11-08: "You fix all 3" (the three things the app review had seen and left as they were). Written up in `docs/reviews/APP-REVIEW-2026-11-08.md`, section 5.

- **Top search box (Operations Web):** the hint said *Name, email, phone or code*, but that box opens the customer drop-off search, which never searches by name (for anyone). It now says *Phone, email or code* (French and Spanish too). The *Customers* list keeps its own hint: it does search by name.
- **Control, passkey set-up:** the request that fetches the passkey options at the set-up step now checks the form token, like every other form. The page's script already sent it, so nothing changes for the person. Without the token the answer is 400.
- **Customer portal when the company's system cannot be reached:** a customer who was signed in was **signed out** if Operations did not answer for a moment (home, profile, address, review pages and *Stay signed in*). Now these pages, the rates page and help show *Please try again* (503, try again in a minute) with a **Try again** button that reloads the same page, and the customer stays signed in. The rates page used to show raw technical text in that case.

**Checks:**
1. Operations Web: the top search box reads *Phone, email or code*; typing a customer's phone still opens them.
2. Control: set up a passkey at the sign-in set-up step (a new staff member, or reset one): it still works.
3. Customer portal, signed in as a customer: stop Operations API for a minute (or its app pool) and open *Profile*: *Please try again* with a *Try again* button. Start it again, press *Try again*: the profile shows, still signed in.

## 73. Sixty-ninth update (2026-11-08): company shipments start from the company phone
**Database: no.** Copy **Operations Web** and **Operations API**. Version 4.0.266. **Settings:** none.

Owner, 2026-11-08: "When a new company registers, the system uses the company phone to create an account for it and we apply the same rules as per the button. It is just the how to start the shipment that changes." Design note: `docs/operations/COMPANY-SHIPMENTS-DESIGN-2026-11-05.md`, section 6.

- **No more *Company shipment* button** on *Customer drop-off*. To start a company shipment, type the company's own phone number (the one in *Company → Profile*) in the search box and choose *Find*: the company's own account opens, marked *Company shipment*. Everything after is unchanged (priced, *Request company use*, approved by someone else).
- **Only people with *Send company shipments*** find it this way. For everyone else the company phone finds customers as usual, never the company account. If a customer also uses that number, both are listed, the company account first.
- **New companies:** the company account is made during company setup, with the company phone.
- **Existing companies:** nothing to run. The first time someone with the right searches at the counter, the account gets the company phone from the company profile (or is made, if the company never sent a company shipment).
- **If the company phone changes** in Control, the new number works once someone opens *Company → Profile* in Operations.
- The company account never gets text messages, as before (it gets no customer notices).

**Checks:**
1. Operations Web, *Customer drop-off*: no *Company shipment* button.
2. As someone with *Send company shipments*: type the company phone (as in *Company → Profile*) and choose *Find*: the company's own account opens, marked *Company shipment*. The last 7 digits or more work too.
3. As a clerk without that right: the same number shows *No customer has this phone number…* (or the customers who use it).

## 74. Seventieth update (2026-11-08): the read-only banner says why
**Database: no.** Copy **Operations Web**, **Operations API** and **Platform API** (the plan answer Operations reads gains two fields). Version 4.0.267. **Settings:** none.

Owner, 2026-11-08: "We can do that" (the banner shown when a company is read-only because an invoice is unpaid).

- **Before:** the banner said only *Your company is in read-only mode*, with no reason and no way forward; billing was linked only at the later *payment due* stage.
- **Now:** *An invoice is unpaid: your company has been read-only since {date}. You can look, but not change anything.* When the company's collections settings end the read-only period, it adds *From {date}, nothing else can be done until it is paid.* Dates are in the company's time zone.
- **The Owner and administrators** get the *Open billing* link. Everyone else reads *The Owner or an Administrator can pay from the billing page.*, and sees no link to a page they cannot open. The *payment due* stage gets the same sentence for other staff.
- Control sends the two dates with the plan answer Operations already keeps for 5 minutes (two new fields; nothing else changes). Until Operations has them, the banner gives the reason alone.

**Checks:**
1. In Control, a test company blocked for non-payment (or past its due date in Pending payment): in Operations, the Owner sees the reason, the date and *Open billing*.
2. A staff member without billing sees the same sentence and *The Owner or an Administrator can pay…*, with no link.
3. Pay the invoice: within a minute the banner is gone.

## 75. Seventy-first update (2026-11-08): claims on the customer portal (claims step 3, part 1)
**Database: yes** (one new column, `ops.TenantSettings.ClaimsOnPortal`, off for every company). Run the global script first. Copy **Operations Web**, **Operations API** and the **customer portal**. Version 4.0.268. **Settings:** none.

Owner, 2026-11-08: "Yes as you propose" (a company setting, off by default) and "Yes, email the customer." Build note: `docs/operations/CLAIMS-STEP-3-BUILD-2026-11-08.md`.

- **New setting**, *Insurance → Claim settings*: *Customers may open claims on the customer portal*. Off until the company turns it on. Shown only to people who manage insurance, as before.
- **On the portal, when it is on:** a booked shipment shows *Open a claim*, and the menu shows *Claims*. The customer chooses what happened (damaged, lost, something missing, late), the parcel or the whole shipment, the day it was found, the amount and its words, with a first photo or document (PDF, PNG or JPEG, 10 MB). One open claim per shipment, parcel and kind, as for staff. The company's deadlines flag a late claim, as for staff.
- **Following it:** the customer's claim page shows its step (received, waiting for you, under review, decided, paid, closed), the company's messages, its own files, the decision with its reason and amounts, and the payment once settled. The customer answers and adds files until the claim is closed. Never shown: internal notes, staff names, the reserve, recoveries, the insurer's details, files staff added. A claim staff opened for a customer is always readable by that customer, even with the setting off.
- **Emails:** the customer gets an email when staff write a message on its claim and when the claim is decided, with a link to the claim on the portal (never for an internal note). In the customer's language.
- **From a ticket:** a *Damage or claim* ticket shows *Open a claim* to people who handle claims; the claims form opens with the ticket's reference and what the customer said already filled in.
- Claims on the portal follow the plan: without the insurance module, the portal offers nothing.
- **Not in this update:** the portal help article on claims (it needs a new round of help screenshots); the declaration file to the insurer and the claims reports come in the next two updates.

**Checks:**
1. After the global script: *Insurance → Claim settings* shows the new box, unticked. On the portal, a booked shipment shows no *Open a claim*.
2. Tick it and save. Within a minute or two, the portal shows *Claims* in the menu and *Open a claim* on a booked shipment. Open one with a photo: it shows *Received* and your file; staff see it under *Support → Claims*.
3. As staff, write a message to the customer on that claim: the customer gets an email and reads it on the portal; an internal note sends nothing and never shows there. Decide it: the customer gets an email and sees the decision.
4. On a *Damage or claim* ticket, *Open a claim* opens the claims form already filled in.

## 76. Seventy-second update (2026-11-08): the declaration to the insurer (claims step 3, part 2)
**Database: yes** (a new table `ops.InsuranceDeclarations`, and `ops.InsuranceCertificates.DeclarationId`). Run the global script first. Copy **Operations Web** and **Operations API**. Version 4.0.269. **Settings:** none.

Owner, 2026-11-08: "Yes, we do it" (claims step 3, as designed: the declaration to the insurer, CSV and PDF, marked as sent). Build note: `docs/operations/CLAIMS-STEP-3-BUILD-2026-11-08.md`, part 2.

- **Found and fixed on the way:** an insured shipment's certificate never took its final value and premium. The design says they are fixed when the shipment is booked; the step existed but nothing called it, so every certificate stayed provisional. Booking now fixes them (the parcels' declared values and the insurance on the booking). Shipments booked before this update are fixed from their invoice the first time a declaration is prepared.
- **The declaration:** a policy for customer shipments that asks for monthly or quarterly declarations shows *Declarations to the insurer* on its page. Once a period has ended, whoever manages insurance prepares it: every live certificate under the policy whose shipment was booked before the period ended and that was never declared. An empty declaration is kept too (nothing to declare). One declaration per policy and period; a certificate goes on one declaration only, so one fixed late goes on the next.
- **The file:** PDF (Letter, landscape) or CSV, in the reader's language: certificate, shipment, booked on, from, to, mode, declared value, premium, currency, with the totals by currency. Never the customer. Then *Mark as sent*, once.
- Who: preparing and marking need *Manage insurance*; downloading needs *See insurance*, as for the rest of the page.

**Checks:**
1. After the global script: open a customer-shipments policy set to *Monthly* declarations. *Declarations to the insurer* shows *Prepare the declaration for* last month.
2. Prepare it: the list shows the period and how many shipments; the PDF and the CSV open; the CSV has one line per insured shipment booked last month, without the customer's name.
3. *Mark as sent*: it shows the date. Preparing the same period again is refused.
4. Book an insured shipment: its certificate PDF shows the final value and premium.

## 77. Seventy-third update (2026-11-08): the claims reports (claims step 3, part 3)
**Database: no.** Copy **Operations Web**. Version 4.0.270. **Settings:** none.

Owner, 2026-11-08: "Yes, we do it" (claims step 3, as designed: the claims reports). Build note: `docs/operations/CLAIMS-STEP-3-BUILD-2026-11-08.md`, part 3.

- **Three new reports** under *Reports → Finance*, for people with *See finance reports and money figures*, like the other money reports (hidden from everyone else):
  - *Claims: loss ratio*: premiums of the insured shipments booked in the period, against claims paid, still reserved and recovered, and the loss ratio in percent. By period or by warehouse.
  - *Claims: open by age*: claims not closed on the end date, by warehouse: how many, by days open (0–7, 8–30, 31–60, 61–90, over 90), and the reserve still held.
  - *Claims: recoveries*: on the claims opened in the period, by whom the money was asked of: how many claims, asked, received, still outstanding. A recovery the insurer pursues itself is not counted.
- Like every report: the chart, the files (CSV, Excel, PDF) and the schedule by email.
- **Not in this update:** a help article on reports (none exists yet).

**Checks:**
1. *Reports* shows the three claims reports under *Finance* for the owner; a person without the finance reports right does not see them.
2. On a claim settled and closed this month with a recovery received, *Claims: recoveries* shows the party with asked and received; *Claims: loss ratio* shows the paid and recovered amounts.
3. *Claims: open by age* lists the claims still open, by warehouse.

## 78. Fix to the global script's last check (2026-11-08)
**Database: no change.** Nothing to copy; the version stays 4.0.270. Only `build/scripts/sql/vixly-v4-database.sql` changes.

- The check at the end of the global script showed *NOT UPDATED* for all three schemas, with `PLATFORM_LATEST`, `OPS_LATEST` and `CUSTOMER_LATEST` in the *file_newest* column. Those are placeholders the file builder fills in with the newest migration names; recent builds of the script skipped that step. The database itself was updated: *db_newest* showed the right migrations.
- The script now names them: platform `20261102202423_SalesFeedAndCheckout`, ops `20261108222141_InsuranceDeclarations`, customer `20261018024801_CustomerFoundation`. Each new migration updates its name here.

**Check:** open the script again in SSMS (close the old tab first) and run it: all three lines show *UP TO DATE*.

## 79. Seventy-fourth update (2026-11-08): the eye in password boxes, and +1 instead of +509
**Database: no.** Copy **Customer Web** (the portal) and **Operations Web**. Version 4.0.272. **Settings:** none.

Owner, 2026-11-08: "Allow the customer signing up to see their password in case they make a mistake"; "The eye inside the control is just fine"; "Remove the +509 everywhere" (the app is for anyone, not only Haiti; use +1).

- **Show password:** every password box on the customer portal (sign up, sign in, new password after a reset, and the two on the profile page) has an eye inside it. Pressing it shows what was typed; pressing it again hides it. The box is hidden again when the form is sent. Without scripts, the box works as before. In English, French and Spanish.
- **Phone examples:** every example that said +509 now says +1, on the portal and in the staff workspace: the sign-up phone label (*Phone, with the country code (for example +1 305 555 0123)*), the recipient's phone, the "wrong phone" messages, the warehouse phone messages and the call-centre numbers hint. The "+509…" placeholders inside the sign-up phone box and the pickup person's phone box are gone. The help article *Create a shipment* follows the new label.
- Phone numbers already saved are not touched.

**Checks:**
1. Open the portal's sign-up page: the phone label shows the +1 example and the phone box is empty, with no +509.
2. Type a password and press the eye: it shows; press it again: it hides. The same on the sign-in page.

## 80. Seventy-fifth update (2026-11-08): no more "Operation cancelled by user" errors
**Database: no.** Copy every site: **Platform API**, **Control**, **Operations API**, **Operations Web**, **Customer Web**, **Public site** (they share the piece that changed). Version 4.0.273. **Settings:** none.

Owner, 2026-11-08: "I am getting a lot of startup errors, I already ask you to fix them" (`System.InvalidOperationException: Operation cancelled by user`, from Platform API's portal check).

- **What it is:** when a site asks another for something and stops waiting (most often while the other site is still starting, or a browser tab is closed), the database query behind it is cancelled. That is normal and nothing is lost. Every site already treats it as normal and writes no error, but SqlClient sometimes reports the cancel as an `InvalidOperationException` instead of its usual database error, and that form was not recognised.
- **Now:** that form is recognised too, only when it comes from SqlClient and only when the caller has really gone. Any other error is still reported as before.

**Check:** start the sites in Visual Studio: the "Operation cancelled by user" exception no longer stops the debugger or appears as an error in the logs.

## 81. Seventy-sixth update (2026-11-08): Control shows only what your rights allow; live counts in both menus
**Database: no.** Copy **Control** (Platform Web) and **Operations Web**. Version 4.0.274. **Settings:** none.

Owner, 2026-11-08: "Are both buttons available for everyone or are they right based?"; "I would add a badge next to Approvals, Contact Requests, Company changes, Zelle payment just like in operations [...] Those badges must be live [...] this should be the same in Operations too"; then "Yes" to hiding Control's menu by rights and to counts that refresh every 30 seconds.

- **Control menu by rights:** each menu item shows only to people whose rights open its page, and a group with nothing left in it is hidden. Home, *Help* and *My account* show to everyone. The pages still refuse on their own, as before. Until now, Control's menu showed every item to everyone.
- **Control home:** *New offer link* shows only with the right to manage offers, and the second button only with the right to create users. That button now says *Invite a user* (it said "Welcome to Vixly Control"). The four cards (companies, subscriptions, invoices, approvals) and the quick links (collections, plans, users, audit) follow the same rule.
- **My account:** it stays in the menu, and your name at the bottom of the menu now opens it too, as in the staff workspace.
- **Live counts in Control:** *Approvals*, *Company changes* and *Zelle payments* already had a count; *Contact requests* now has one too (requests not yet answered). All four now refresh every 30 seconds while Control is open, as well as when you move to another page.
- **Live counts in the staff workspace:** the menu counts (*Payments to verify*, and new reviews on the website) refresh every 30 seconds while the tab is in view, and at once when you come back to the tab. Each person gets only the counts their rights let them see.

**Checks:**
1. Sign in to Control as someone with only billing rights: the menu shows home, the billing pages and settings, *Help* and *My account*; no companies, users or security group. The home page shows no *New offer link* or *Invite a user*.
2. Click your name at the bottom of the menu: *My account* opens.
3. Send a contact request from the public site: within 30 seconds, *Contact requests* shows 1 for people who may read them, without clicking anywhere.
4. In the staff workspace, record a Zelle payment at the counter: within 30 seconds, *Payments to verify* shows it for the person who verifies payments, without reloading.

## 82. Seventy-seventh update (2026-11-10): Help just above the name card in Control
**Database: no.** Copy **Control** (Platform Web). Version 4.0.275. **Settings:** none.

Owner, 2026-11-10: "Let's move the control help menu just above the button, put a line above it just like above settings."

- *Help* leaves the *System settings* group and sits at the bottom of the menu, just above your name card, with a question-mark icon and a line above it (the same line as between the menu groups). It stays in view while the menu scrolls, and shows to everyone signed in.

**Check:** open Control: *Help* is just above your name at the bottom of the menu, with a line above it; *System settings* starts with *Jobs*.

## 83. Seventy-eighth update (2026-11-10): Help stays in view in the staff workspace and the customer portal
**Database: no.** Copy **Operations Web** and **Customer Web** (the portal). Version 4.0.276. **Settings:** none.

Owner, 2026-11-10: "I like that you make it fix it doesn't scroll up, do the same for operations and customer portal."

- **Staff workspace:** *Help* leaves the scrolling menu and sits just above the name card, with a line above it, as in Control. It stays in view however far the menu scrolls.
- **Customer portal:** the portal has no side menu; *Help*, the languages and *Sign out* are in the top bar. On a computer or tablet the top bar now stays at the top of the screen while the page scrolls, so *Help* is always in reach. On a phone the bar wraps onto several lines, so it scrolls with the page as before.

**Checks:**
1. Staff workspace: scroll the menu: *Help* stays just above your name.
2. Portal (on a computer): open a long page such as *Shipments* and scroll down: the top bar with *Help* stays at the top.

## 84. Seventy-ninth update (2026-11-10): real screens on the Features page, a demo video, and a phone number on Contact
**Database: no.** Copy the **Public site** and **Platform API**. Version 4.0.277.
**Setting (data, in Control):** *Billing settings → Support phone*: enter `+18664164371` (TechCrafters' number). Until then the Contact page shows no phone.

Owner, 2026-11-10 (from the review of vixly.ltd): "you can use the demo company to take real screenshot but avoid to disclose our features too openly"; "Yes for the demo video, make like real people using vixly"; "for vixly people should use 866-416-4371 which is TC phone number"; "I want to keep the sketches on the landing page, I want the screenshot for the features."

- **Features page:** the seven chapter sketches are replaced by screenshots of the real screens: shipments, parcels, dispatches, packages on hand, invoices, the customer portal, and branches and warehouses. Each shows one screen's main panel only (no menu, settings or set-up pages), with fictional demo people. Each has a short description for screen readers in English, French and Spanish. The page's intro and the home page keep their sketches.
- **Home page:** a new *See Vixly at work* section just below the top, with a 67-second video (no sound, captions in the picture) in the visitor's language: finding a customer at the counter, creating the shipment with its live price, scanning parcels at the warehouse, planning the dispatch and taking the payment. It loads only when played.
- **Contact page:** *Prefer to talk? Call us:* with Vixly's support phone, read from Control's company profile (support phone, else the company phone), as a link that calls it on a phone. WhatsApp is left for a later update.
- Platform API: new anonymous `GET /registration/contact` (support phone and email only, cached 5 minutes, rate-limited like the plans).

**Checks:**
1. In Control, enter the support phone; within 5 minutes, `/en/contact` shows *Call us: +1 866-416-4371*.
2. `/fr/` shows *Voir Vixly à l'œuvre*; the video plays with French captions.
3. `/es/features` shows a screenshot in each chapter.

## 85. Eightieth update (2026-11-11): payments on a credit account at the cashier, and a smaller video on the public home page
**Database: yes** (a new table `ops.AccountPayments`, `ops.Payments.AccountPaymentId`, and `ops.Invoices.ChargedOn` and `ChargedAmount`, filled in for invoices already charged to an account). Run the global script first. Copy **Operations Web**, **Operations API** and the **Public site**. Version 4.0.278. **Settings:** none.

Owner, 2026-11-11: "We have not build a way to collect money from credit customers." And: "I find the video too big on the home page of the public site."

Package 1 of 4 of the credit account design:
vixly/operations/credit-account-payments-design-2026-11-11.md

- **Receive a payment** on a credit account, at the cashier (a button next to *Account balance* when the customer found has an account) and on the credit account page (only for people who take payments; hidden as well as refused). Any amount up to the balance, with the same payment lines as an invoice (cash with change, cheque, Zelle, bank transfer, the company's own methods), one click for the balance or what is overdue, and the place it is received when the person takes payments in several places.
- **Where it goes:** the oldest due date first (interest first, once package 4 adds it); the last invoice can be partly paid. Behind it, one payment per invoice paid, so drawers, *Payments to verify*, reports and the API work as before. Checking one Zelle or transfer line checks it on every invoice it paid.
- **The receipt** has its own number series (RCP), lists what it paid and the balance before and after, opens as a page with *Print the receipt* (PDF), and is emailed to the customer in their language with the PDF attached.
- An invoice charged to an account now reads **Charged to account** (French *Porté au compte*, Spanish *Cargado a la cuenta*) and has no *Pay* at the cashier: it is paid on the account.
- **Statement:** adds the payments received this month, the credit limit and what is available.
- **Public site:** the demo video on the home page is at most 720 pixels wide and centred (full width on a phone).
- Help: new article *Receive a payment on a credit account* (staff, three languages).
- Not in this update (later packages): paying more than the balance, a card for an account payment, *Pay my account* on the portal, the contract and interest.

**Checks:**
1. After the script, for each credit account the balance on its page is the same as before.
2. At the cashier, find a credit customer: *Account balance: …* with *Receive a payment*. Take a cash payment smaller than the balance: the receipt lists the invoices paid; the drawer's expected cash goes up by the amount.
3. Try an amount above the balance: *The payment is more than the balance on the account.*
4. Someone with only the credit department's right sees no *Receive a payment* on the account page.
5. `/` on the public site: the video is smaller and centred.

## 86. Eighty-first update (2026-11-11): Pay my account on the customer portal
**Database: yes** (`ops.CardCharges.InvoiceId` may now be empty, for a card payment on an account; two indexes changed). Run the global script first. Copy **Operations Web**, **Operations API** and the **customer portal**. Version 4.0.279. **Settings:** none (the portal offers the ways already chosen in *Settings → Payments*).

Package 2 of 4 of the credit account design:
vixly/operations/credit-account-payments-design-2026-11-11.md

- **Pay my account** on the portal's credit account panel, for an account with something owed and at least one way to pay offered on the portal. The customer chooses **the balance**, **what is overdue** or **another amount** (up to the balance), then how: **card** (the company's Stripe page), **Zelle** or **bank transfer** (the details with the customer code to write in the memo, then *I have sent the payment*).
- Card: recorded on the account once Stripe says it is paid, the oldest charges first, then the receipt is emailed. If the balance dropped meanwhile (paid another way), nothing is applied and it is written in the audit log, as for an invoice: refund it from Stripe.
- Zelle and bank transfer: recorded at once and waiting in *Payments to verify*; the panel shows *Waiting for confirmation* until someone confirms it.
- The panel lists the latest payments with their receipt (PDF).
- An invoice charged to the account reads **Charged to account** on the portal and no longer offers a card payment of its own.
- Help (staff): the article *Receive a payment on a credit account* mentions the portal. The portal's own help gets an article with the next set of portal screenshots.
- Still to come: a card for an account payment at the cashier, the contract (package 3) and interest (package 4).

**Checks:**
1. Portal, as a customer with a charged invoice: *Your credit account* shows *Pay my account*; the page offers the balance and, when something is overdue, *What is overdue*.
2. Pay a small amount by card with a Stripe test card: back on the portal, *Thank you: your payment is confirmed.* with *See the receipt*; in Operations, the credit account lists the payment.
3. Report a Zelle payment: it shows *Waiting for confirmation*; it appears in *Payments to verify*.

## 87. Eighty-second update (2026-11-11): the credit contract, signed on the portal
**Database: yes** (new tables `ops.CreditContracts` and `ops.CreditSignatures`; new columns on `ops.CreditAccounts` for the signature and the figures waiting for it). Run the global script first. Copy **Operations Web**, **Operations API** and the **customer portal**. Version 4.0.280. **Settings:** none.

Package 3 of 4 of the credit account design:
vixly/operations/credit-account-payments-design-2026-11-11.md

Owner, 2026-11-11: "We have to also give tenant a way to enter their credit contract so customer can sign it on their portal"; "No charge before the contract is signed: Yes, definitely"; signing "on the portal, the customer should be able to use their mobile".

- **Credit → Credit contract** (people with the credit department's right, with the second check): upload the contract as a **PDF per language** (English, French, Spanish, at least one; up to 10 MB each; refused if it is not a real PDF or needs a password). Each upload is a new version. **Sample contracts in Word** (three languages) to adapt with a lawyer, marked *Example only*. First contract: a tick to ask current customers to sign (their accounts keep working meanwhile); later versions: a tick to ask everyone again, otherwise the version applies to new accounts only.
- **No new account without a contract.** A new account is *Waiting for the customer's signature*: nothing can be charged to it until signed. The customer gets an email with a link, reminders after 3 and 7 days (the hourly statement job), and a notice on the portal's credit account panel.
- **Signing on the portal, phone first:** the account terms in large type, *Read the contract*, the tick *I have read and agree to the contract and these account terms*, the full name, *Sign*. Kept: the contract version, language, the figures signed, the name, date and time, device address and browser.
- **The signed copy:** one PDF made of the company's contract, the *Account terms* sheet and a signature page; emailed to the customer, under *My contract* on the portal and on the account page (*Signed on … by …*).
- **At the counter:** the account page shows a QR code to the signing page while a signature is waiting.
- **Changing an account:** a higher limit or new terms wait for the customer's signature (the account keeps its signed figures and shows the waiting ones); a lower limit applies at once and is still sent for signature. Accounts opened before any contract change at once, as before, until the company has a contract.
- **Credit** list: a *Not signed* link lists the accounts waiting.
- Help: new staff article *The credit contract and signatures*.
- Not in this update: interest (package 4; the account terms say *No interest* until then); the portal's home page notice and the return to the signing page after signing in (the customer finds the notice on the account panel).

**Checks:**
1. *Credit → Credit contract*: download a sample, upload a PDF; version 1 is listed with its file.
2. Open an account: it reads *Waiting for the customer's signature*, with a QR code; billing an invoice to it is refused.
3. On the portal as that customer (a phone is fine): *Your credit account needs your signature* → sign; the email with the signed copy arrives; the account becomes *Active*.
4. Raise the limit: the account page shows the new figures waiting; the customer is asked to sign.

## 88. Eighty-third update (2026-11-11): interest on overdue credit accounts
**Database: yes** (new columns `ops.TenantSettings.ChargeInterest`, `InterestMonthlyRate`, `InterestMinimum`, and `ops.CreditAccounts.InterestMonth`). Run the global script first. Copy **Operations Web** and **Operations API**. Version 4.0.281. **Settings:** *Settings → Credit → Interest on overdue amounts* (off by default).

Package 4 of 4 of the credit account design:
vixly/operations/credit-account-payments-design-2026-11-11.md

Owner, 2026-11-11: "we should allow tenant to charge interest if they choose. If tenant charges interest a 2,500.00 will first go against the interest then the difference goes to the balance"; "Monthly"; "No grace period"; a minimum charge; counted day by day and charged once a month.

- **Settings → Credit:** *Charge interest on overdue amounts*, *Monthly rate (%)* (up to 10), *Minimum interest charge* (empty: none).
- **Signed terms only (A-9):** the rate and minimum go into the *Account terms* the customer signs (the sheet now shows them). No signed rate, no interest, even with interest turned on. Changing the company's rate never changes a signed account; ask the customer to sign again (raise or lower a figure, or a new contract version asked of everyone).
- **The monthly charge:** on the 1st (the company's day) for the month before, each account once: each day a charge is past its due date, what was still owed on it at the end of the day earns the daily rate (monthly rate × 12 ÷ 365); never on interest; only from the day the terms were signed. The month's total is rounded to the cent once; above zero but below the minimum, the minimum. It is posted as its own invoice (*Interest for October 2026*, reference `INT-2026-10`) charged to the account and due at once. It runs in the hourly statement job, before the statement notices.
- **Payments** go to interest first (already in package 1), then the oldest charges.
- **Statement:** the interest invoices appear with the charges, and a line gives the signed rate and minimum.
- Help: *Credit account settings* explains interest.

**Checks:**
1. *Settings → Credit*: turn interest on at 1.5% and save; the next account terms signed show *1.5% a month*.
2. For a signed account with a charge overdue last month, after the 1st the account shows an *Interest for …* invoice; it is charged once only.
3. A payment on that account pays the interest first (the receipt lists it first).

## 89. Eighty-fourth update (2026-11-19): plan and licences, Platform and Control (package 1 of 2)
**Database: yes** (new columns on `platform.Subscriptions`: `PendingPlanId`, `PendingVersionId`, `PendingTerm`, `PendingLicences`, `PendingEffectiveUtc`, `PendingByUserId`, `PendingUtc`, `LicenceNoticeStage`, `LicenceNoticeForUtc`; migration `PlanAndLicences`). Run the global script first. Copy **Platform API** and **Control** (Platform Web). Version 4.0.282. **Settings:** none.

Package 1 of 2 of the plan and licences design (package 2 is the *Plan and licences* section on the company's Company page):
vixly/operations/plan-and-licences-design-2026-11-19.md

Owner, 2026-11-19: "a company cannot just remove or allocate a license to another device, they have to request a license release to Control/Platform. Only platform can release license from a device"; extra licences usable "after the invoice is paid"; a downgrade is "schedule[d] and require[s] the release"; at renewal without the releases "the downgrade is cancelled"; when an override ends, bill the extra licences ("Ok as per your suggestion").

- **Paid first (P-2, P-3):** when the company itself buys licences or moves to a dearer plan, the prorated invoice is created as before, but nothing changes until it is paid. Paid: the plan and licences apply at once (history: *Changed …*). Not paid by its due date: the change lapses, the invoice is voided by a credit note (reason *Plan or licence change not paid by its due date*), and the subscription is **not** put past due for it. While a change waits, no other change can be asked. Changes made by Control staff still apply at once.
- **Downgrades (P-4, P-5):** a decrease is always scheduled for the renewal and is now accepted even while more devices hold a licence than the new number (it must still be within the new plan's limit). At renewal, if too many devices still hold a licence, the decrease is cancelled, the company renews as it is and the owner is emailed why.
- **Release is always a request (P-6):** the release allowance is gone for companies; every release they ask for waits in Control's review queue (*Licences → awaiting review*), and only Control frees the licence. Lost or stolen still stops the device at once and keeps its licence until Control decides (P-7). Control's company licence card no longer shows *Release allowance*; the permission now reads *Decide the licence releases companies ask for*.
- **Above the limit (P-10, P-11):** when an override ends (or is lowered) while more devices hold a licence than the plan allows, the owner is emailed at once and again 14 and 3 days before the renewal; no licences can be bought and no new device approved meanwhile. At the renewal, unused licences above the limit are dropped and those still in use are billed with the renewal at the plan's price (history: *Licences set to … at renewal*), and the owner is emailed.
- **Control:** a company's subscription shows *Asked on …* while a change waits for payment. New history lines and audit actions in English, French and Spanish.
- **Operations:** nothing to copy now; the subscription answer it reads gains the waiting change (used by package 2).
- **Emails:** the licence emails send the owner to *Company → Billing, plan and licences* (the tab package 2 renames).
- **Packages (owner, 2026-11-19: "Yes do fido2 bump"):** `Directory.Packages.props` keeps Fido2 4.3.3 and pins `System.Formats.Cbor` to 9.0.24: Fido2 brought 9.0.0, which has a known denial-of-service flaw (GHSA-vmv3-wvjp-wqpj, fixed in 9.0.24). Only Platform uses it (passkeys). The other package versions in the file are left as they are on your copy.

**Checks:**
1. In Control, change a company's licences from its subscription page: the change applies at once, as before. (Buying from the company's side is checked with package 2.)
2. Ask for a release of a device from Operations: it shows *Release requested*, and the device appears in Control's review queue; approving it frees the licence.
3. In Control, a company's licence card no longer shows *Release allowance*.

## 90. Eighty-fifth update (2026-11-19): Billing, plan and licences in the company workspace (package 2 of 2)
**Database: no.** Copy **Operations Web** and **Platform API** (a new call: the company cancels its scheduled change). Package 1 (4.0.282) must be in place first. Version 4.0.283. **Settings:** none.

Package 2 of 2 of the plan and licences design:
vixly/operations/plan-and-licences-design-2026-11-19.md

Owner, 2026-11-19: "give companies a way to see the license they're currently subscribed to while showing them a way to upgrade/downgrade. Under their license list give them possibility to purchase more licenses however, they cannot go over what their plan allowed"; "update the company page to billing, plan and licenses".

- **The tab:** *Company → Billing* is now *Billing, plan and licences* (fr *Facturation, forfait et licences*, es *Facturación, plan y licencias*). Only the Owner and Administrators see it (hidden as well as refused). It holds, in order: **Plan and licences** (plan, status, term, price per licence, renewal, licences in use and bought, the limit in force), **Buy licences**, **Change plan**, the **Licences** list, then the invoices and billing documents as before.
- **Buy licences:** a total up to the limit; at the limit the tab says to change to a larger plan. **See the price** shows what is charged now; **Confirm the change** asks for the authenticator code. The new licences count once the invoice is paid; a notice with **Pay now** shows meanwhile. Nothing else can be changed while a change waits for payment.
- **Change plan:** plan, term and licences, with the same preview and confirmation. A smaller plan, fewer licences or another term is scheduled for the renewal, with how many devices to release first; **Cancel the scheduled change** keeps the plan as it is.
- **Licences:** one row per licence bought, the devices holding one first (a device waiting for release, or blocked as lost, still holds its licence; the old list showed those as free). On a device: **Request release** (the reasons, without lost or stolen), **Block** (lost or stolen: stops the device at once, its licence stays until Control decides), and **Withdraw the request** while a release waits.
- **Tabs:** the Company tabs now show only what the person may open. The Owner and Administrators no longer have a separate *Licences* tab (the list is on *Billing, plan and licences*); people who see devices without billing keep it.
- **Over the limit:** when more devices hold a licence than the plan allows, the tab says how many to release and that the extra licences are billed at the renewal.
- Help: new article *Your plan and licences* (Owner and Administrators); *Your plan's shipments each month* and *What your plan includes* now point to the renamed tab. Texts that said "under Billing" now say *Company → Billing, plan and licences*.

**Checks:**
1. As the Owner, open *Company → Billing, plan and licences*: the plan, the licences in use and the limit show; there is no *Licences* tab.
2. *Buy licences* one more, *See the price*, confirm with your code: an invoice appears with *Pay now*, and the licences stay the same until it is paid.
3. Enter a number above the limit: *Your plan does not allow that many licences.*
4. On a device, *Request release*: it shows *Release requested*, and it appears in Control's review queue; *Withdraw the request* takes it back.
5. Signed in as a staff member who is not an Administrator: no *Billing, plan and licences* tab.

## 91. Eighty-sixth update (2026-11-19): plan cards, and no error on an old sign-in page
**Database: no.** Copy **Operations Web**. Version 4.0.284. **Settings:** none.

- **Change plan as cards (owner, 2026-11-19: "make the change plan a number of cards with the mention current on the one the tenant is currently subscribed to, downgrade to the one(s) below the current and upgrade"):** under *Billing, plan and licences*, each plan offered is a card, cheapest first: the company's plan marked *Current plan*, those before it *Downgrade*, those after it *Upgrade*. Each card shows the price per licence a month and a year and its licence range, with the term, the licences and a *Downgrade to …* / *Upgrade to …* button (on the current card, *See the price*). The preview and the confirmation with the code are unchanged. Help updated in English, French and Spanish.
- **Old sign-in page (the "Invalid anti-forgery token" error):** a sign-in form sent from a page opened before signing in or out in another tab no longer ends on an error page; it goes to the workspace (already signed in) or a fresh sign-in page. The form itself is still refused; other forms are unchanged.

**Checks:**
1. *Billing, plan and licences*: the plans show as cards, yours marked *Current plan*.
2. Open the sign-in page in two tabs, sign in in one, then sign in again from the other: you land in the workspace, not on an error.

## 92. Eighty-seventh update (2026-11-19): contact us in the website footer
**Database: yes** (new columns `ops.TenantBrands.Draft_ContactEmail`, `Draft_ContactHours`, `Published_ContactEmail`, `Published_ContactHours`; migration `SiteContact`). Run the global script first. Copy **Operations Web**. Version 4.0.285. **Settings:** none.

Owner, 2026-11-19: "on tenant landing page I would add a default email address. Also I would show a list of phone number per country"; every number of a country; the email only when typed ("Leave it empty"); "a general single contact point, like info@… General company hours is a good idea."

- **Website editor (*Website*):** a new *General contact* box with *Contact email* and *Company hours*, saved with the draft and shown once published. Empty fields are not shown; there is no fallback to the company profile email.
- **Footer of every website page:** *Contact us* with the email (a mail link) and the hours, then each country that has contacts under *Locations*, with its flag, **every** call-centre number (tap to call) and WhatsApp when set. Nothing entered: no *Contact us* at all. Country emails and hours stay on the Locations page.
- The search-engine data of the company gains its contact email.
- Help: *Your company website* explains the box (English, French, Spanish).

**Checks:**
1. *Website*: enter *info@…* and the hours, save, publish: the footer shows them on the home and Locations pages.
2. With country contacts under *Locations*, the footer lists each country with all its numbers.
3. Clear both fields and publish: only the numbers remain; with no contacts either, *Contact us* disappears.

## 93. Eighty-eighth update (2026-11-19): contacts per country are phone numbers only
**Database: yes** (migration `CountryContactPhonesOnly` **drops** `ops.CountryContacts.Email`, `Hours` and `SortOrder`; the owner confirmed nothing was entered in them). Run the global script first. Copy **Operations Web**. Version 4.0.286. **Settings:** none. After this script, an older Operations Web no longer runs on the database (it still reads those columns): roll back the script and the site together.

Owner, 2026-11-19: "I said we were going to have one single contact email and what about the Order what is it for?"; "you can update the db … Make sure it is not confusing".

- **Add a contact / Edit a contact** (*Locations → Contacts per country*): only *Country*, *Label (optional)*, *Phone numbers* and *WhatsApp number*. *Email*, *Opening hours* and *Order* are gone. A line under the form says the email and hours are the company's one general contact, with a link to *Website → General contact*.
- **Order:** countries are listed A to Z by their name in the reader's language, in the staff list, the website footer and the Locations page; no number to type.
- **Website:** the Locations page shows only the numbers and WhatsApp per country; the search-engine data uses the general email.
- Help: *Branches and warehouses* gains *Phone numbers per country* (English, French, Spanish).

**Checks:**
1. *Locations → Add a contact*: no Email, Opening hours or Order; the link opens the website editor at *General contact*.
2. With contacts for Haiti and the United States, the English footer lists Haiti first; the French one lists *États-Unis* first (each language sorts its own names).

## 94. Eighty-ninth update (2026-11-19): a Contact page on the company website
**Database: yes** (migration `SiteContactHours` widens `ops.TenantBrands.Draft_ContactHours` and `Published_ContactHours` from 120 to 200 characters; no data changes). Run the global script first. Copy **Operations Web**. Version 4.0.287. **Settings:** none. An older Operations Web still runs on the widened columns.

Owner, 2026-11-19: "What do you think about a contact us page? I want that page to be nice, I don't want it to be like a simple directory"; "In the footer, I just need the staff login, nothing else"; "On the contact page I don't need track a package it should be all about communication"; "We just showing an email not building a contact form"; one set of hours.

- **New page `/{language}/contact`** (menu item *Contact* on every page, in the sitemap): a welcome band (headline and introduction, editable per language under the new *Contact page* text group, with defaults), the general email, and "Open now · closes at …" or "Closed · opens … at …" when hours and the company's time zone are set; *How to reach us* cards (Call us, WhatsApp, Email us, each only when the company has it); *Where are you?* with one tab per country (A to Z), the chosen country's numbers (tap to call), WhatsApp and public locations with directions; *Before you write* (the first four home page questions, with a link to all); the week's opening hours with today marked. No form, no tracking.
- **Country chosen** from `?country=`, else the visitor's country from the connection when the company has contacts or locations there, else the first country. The page is cached by the browser only (`private, max-age=60`), as it differs per visitor.
- **Footer:** only the logo, the short description, social links, the copyright and *Staff login*. The *Contact us* block and the menu column are gone; `Site/SiteFooterContact.razor` is deleted.
- **Website editor → General contact:** *Company hours* is now a week table: two openings per day (from–to), a closed day left empty. Overlaps, an end before its start or half a range are refused with a reason. Hours typed as free text in 4.0.285 are not read; enter them again in the table.
- **Fix to 4.0.284:** a sign-in form sent from an out-of-date page still goes to the workspace, but a sign-in post with no antiforgery cookie at all (not from one of our pages) is refused again (400) instead of redirected.
- Help: *Your website* gains *Contact page* (replacing *Contact in the footer*); *Branches and warehouses* points to the Contact page (English, French, Spanish).

**Checks:**
1. *Website → General contact*: enter Monday 08:00–12:00 and 13:00–17:00, save and publish. Enter 12:00–08:00 on a day: the save is refused with "Check the opening hours".
2. Open `/en/contact`: the email card opens the mail app; the hours list shows Monday's two openings and the other days *Closed*. With the time zone set (*Settings*), the welcome band says open or closed.
3. With contacts in Haiti and the United States, `/en/contact?country=us` shows the United States numbers and places; the Haiti tab switches back.
4. Every page's footer shows only the brand, copyright and *Staff login*; the header shows *Contact* (French *Contact*, Spanish *Contacto*).
5. `/sitemap.xml` lists `/en/contact`, `/fr/contact`, `/es/contact`.

## 95. Ninetieth update (2026-11-19): back links return to where you came from, in Control (1 of 3)
**Database: no.** Copy **Control** (Platform Web). Version 4.0.288. **Settings:** none.

Owner, 2026-11-19: "while we're in the tenant page we cannot go back to subscription … I would all redirection to remember their origin and the back button to return to the calling page." Decisions: the link names the page it returns to; Control, the staff workspace and the customer portal each in their own package; the browser's Back button improved in Control where it adds no complexity.

- **How it works:** a link inside Control's pages carries the page it was opened from (`?from=/subscriptions?status=past_due`). The detail page's back link returns there, filters and page number included, and says where: *Back to Subscriptions* (French *Retour à « Abonnements »*, Spanish *Volver a Suscripciones*). From a page that is not in the menu (a tenant, an invoice) it says *Back*. Opened from a bookmark or an email, the back link goes to its usual list with its usual text.
- **Chains:** Subscriptions → tenant → invoice → back to the tenant → back to Subscriptions. Tabs and filters on a page keep its origin.
- **Detail pages that had no back link** gain one: legal document, tenant change request, Zelle claim, collection case, device, lead.
- **Browser Back after creating** a plan, offer, promotion, legal document, department, role or user: the new page replaces the form in the history, so Back goes to the list, not to an empty form. Deleting a legal document returns to its origin the same way.
- **Security:** an origin is accepted only as an address inside Control (it must start with `/`; never `//`, a backslash, a scheme such as `https:` or `javascript:`, a `..` segment, a `#`, control characters, or more than 1,500 characters). Anything else is ignored and the usual list is used, so the link can never send anyone to another site. The script runs only inside the signed-in workspace (`main[data-vx-return]`), never on sign-in pages; it skips other sites, downloads, files, sign-out and language links. Every value is HTML-encoded.
- New shared pieces (used by the next two packages too): `Vixly.Shared.Hosting/Navigation` (`VixlyReturnAddress`, `VixlyReturn`, `IVixlyReturnPages`, `VixlyReturnSetup`) and `Vixly.Shared.UI/wwwroot/vixly-return.js`.

**Checks:**
1. *Subscriptions*, filter by a status, open a tenant: the link at the top reads *Back to Subscriptions* and returns to the filtered list.
2. Open the same tenant from *Tenants*: *Back to Tenants*. Open it from a bookmark: *Back to tenants* (the usual link).
3. Change `?from=` in the address bar to `https://example.com`: the back link goes to *Tenants*.
4. Create a plan, then press the browser's Back button: you are on *Plans*, not on the empty form.

## 96. Ninety-first update (2026-11-19): back links return to where you came from, in the staff workspace (2 of 3)
**Database: no.** Copy **Operations Web**. Version 4.0.289. **Settings:** none. Needs 4.0.288's shared pieces (already in place when the source is up to date).

- Every back link on a staff detail page (about 50 pages: customers, invoices, bills, claims, tickets, arrivals, supplies, cashier, credit, help and others) returns to the page it was opened from, filters included, and says *Back to Customers* (French *Retour à « Clients »*, Spanish *Volver a Clientes*) for a menu page, or *Back* for another page. Without an origin it is the usual link with its usual text.
- **After a save:** a form sent from a detail page keeps the origin on the page it redirects to, so *Back* still returns to the list (the server adds it to the redirect, only inside `/staff`, never to a sign-in step or to the origin itself).
- **Security:** origins are accepted only under `/staff` (never another site, the customer portal, `//`, a backslash, a scheme, a `..` segment, a `#`, control characters, or over 1,500 characters); anything else is ignored. The script runs only in the signed-in workspace (`main[data-vx-return]`).
- The customer screen's *Back* buttons and the sign-in pages are unchanged.

**Checks:**
1. *Customers*, search for a customer, open it: *← Back to Customers* returns to the search results.
2. On that customer, change the status and save: the back link still returns to the search results.
3. Put `?from=https://example.com` on a customer page: the back link goes to *Customers*.

## 97. Ninety-second update (2026-11-19): back links return to where you came from, in the customer portal (3 of 3)
**Database: no.** Copy **Customer Web**. Version 4.0.290. **Settings:** none. Needs 4.0.288's shared pieces (already in place when the source is up to date).

- The portal's back links (package, shipment, pre-alert, ticket, claim, invoice payment, credit, help) return to the page they were opened from and say *Back to Packages*, *Back to Invoices* and so on (French *Retour à « … »*, Spanish *Volver a …*), or *Back* for another page. Without an origin, the usual link and text.
- After a form is sent, the page it redirects to keeps the origin, inside `/customer` only.
- **Security:** origins are accepted only under `/customer` (never the staff workspace, another site, `//`, a backslash, a scheme, a `..` segment, a `#`, control characters, or over 1,500 characters). The script runs only for a signed-in customer: sign-in, sign-up, reset and invitation pages never carry an origin, so their tokens are never copied.

**Checks:**
1. Signed in as a customer, *Invoices*, open an invoice's *Pay*: *Back to Invoices* returns to the list as it was.
2. Put `?from=https://example.com` on that page: the back link goes to the invoices list with its usual text.

## 98. Ninety-third update (2026-11-20): a delivered or collected shipment shows Completed
**Database: no.** Copy **Operations Web** and **Customer Web**. Version 4.0.291. **Settings:** none.

- A shipment reads **Completed** (French *Terminé*, Spanish *Completado*), with the date and time, once every parcel is delivered by the driver or collected at the pickup counter. The app already saved that moment; the status now shows it. Both steps refuse an unpaid shipment (paid, collected at the door, or charged to the account), so a completed shipment is never unpaid.
- Shipments desk: a new **Completed** view with its count; **To send** no longer lists completed shipments. The list adds *· Completed* after the number, and the CSV export's status column says *Completed*.
- Counter (customer's shipments) and the customer's page in the workspace say **Completed** instead of Booked, Delivered or Picked up.
- Customer portal: once delivered or collected, the shipment page no longer shows the "final and fixed" or "to pay at the destination" notices; the "Delivered on …" / "Collected on …" line stays.
- Help: *Use the shipments desk* explains Completed (en, fr, es).
- Nothing becomes locked: documents, labels and costs stay available.

**Checks:**
1. Open SH26000002 (all parcels collected): the status reads *Completed · date*.
2. *Shipments*: it is no longer under *To send*, and appears under *Completed*.
3. A shipment still on its way stays *Booked* and under *To send*.

## 99. Ninety-fourth update (2026-11-25): the company's own terms and privacy notice for its customers (1 of 3)
**Database: yes.** Run the global SQL script in SSMS (migration `CustomerTerms`: two new tables, `ops.CustomerTermsDocuments` and `ops.CustomerTermsAcceptances`). Copy **Operations Web**. Version 4.0.292. **Settings:** none.

- New page **Settings → Terms and privacy** (`/staff/settings/terms`) for the company's terms of service and privacy notice, in English, French and Spanish. Optional: nothing changes for customers until a version is published.
- New right **Write and publish the terms and privacy notice for customers** (`ops.customer_terms.manage`), company-wide only; the Owner and administrators hold it. Without it, the menu item, links and page are hidden, and every action is refused.
- **New version** starts from **the starting text** (a plain template filled with the company's name, email, phone, website, free storage days and claim deadline), from the version in effect, or blank. Points the company must decide are marked `[[ … ]]`; publishing is refused while any is left. The editor says the template is not legal advice.
- Versions: draft, scheduled (a future date), in effect, replaced. A published version never changes and is never deleted; English is required, and a missing language shows English. Terms can be "notice only" for a small change.
- Website: `/{language}/terms` and `/{language}/privacy` once published (not found before), linked in the footer and the sitemap. The text is Markdown shown without raw HTML; only https, http, mailto, tel and same-site links keep their address; pictures are dropped.
- Acceptance records (version, language, exact text hash, time, source) are stored from the next update: the customer portal asks at sign-up and sign-in (4.0.293), the counter records it (4.0.294).
- Help: *Suspend, reactivate, close or ban a customer* gains a section on the terms (en, fr, es).

**Checks:**
1. Run the global script; open **Settings → Terms and privacy** as the Owner: two empty sections.
2. **New version**, start from **The starting text**: your company's name is in the text; **Publish** is refused while `[[ … ]]` points remain.
3. Replace them (or empty French and Spanish), **Publish**: `https://<company>/en/terms` shows it and the footer links it.
4. Sign in as a clerk without the right: no **Terms and privacy** in the menu.

## 100. Ninety-fifth update (2026-11-26): customers accept the company's terms (2 of 3)
**Database: no** (the tables came with 4.0.292). Copy **Operations API**, **Customer Web** and **Operations Web**. Version 4.0.293. **Settings:** none. Needs 4.0.292.

- **Sign-up:** when the company's terms in effect need acceptance, the portal's sign-up asks for the box *I have read and accept the terms of service*, with links to the terms and the privacy notice on the company's website. Without the box, or for a version replaced while the page was open, sign-up is refused with the reason.
- **New terms come first:** a signed-in customer whose company published terms they have not accepted sees only them (*Our terms have changed*: what changed, the text, *I accept*, *Sign out*). Operations refuses every other portal call for that customer until they accept, so no page can be reached around it; only their name, the terms, accepting and signing out stay open. Existing and V3-migrated customers are asked at their next sign-in.
- Each acceptance records the version, the language shown, the exact text (SHA-256), the time, the source (sign-up or sign-in), the address and the browser.
- A version the company only tells about (notice only), and any new privacy notice, show a one-line link on the portal's home page for 30 days.
- **Email at publishing:** *Tell my active customers by email when it takes effect* (off by default). The hourly reminder job sends it in batches of 500, resuming where it stopped; the email links to the terms on the company's website.
- A published version reaches the portal within a minute.
- Help: the section on the terms mentions acceptance and the email (en, fr, es).

**Checks:**
1. With terms in effect that need acceptance, open the portal's sign-up: the box and the two links show.
2. Sign in as an existing customer: the terms page shows first; *I accept* opens the portal.
3. Open `/customer/packages` directly before accepting: it shows the terms instead.

## 101. Ninety-sixth update (2026-11-26): the counter records a customer's acceptance of the terms (3 of 3)
**Database: no.** Copy **Operations Web**. Version 4.0.294. **Settings:** none. Needs 4.0.292 and 4.0.293.

- The counter's customer page and the customer's page in the workspace show **Terms of service**: *Accepted* (version, date and time, how) or *Not accepted* with the version in effect. Shown only when the company has terms that need acceptance, or the customer accepted some before.
- At the counter, for a customer who does not use the portal: the customer reads the terms (*Open the terms to read or print*), then signs on the screen (*Record the acceptance*), or signs a printed copy that is scanned (*Record the signed paper*, PDF, PNG or JPEG up to 5 MB). The staff member is recorded with the acceptance, and the signature or scan is kept as its proof.
- **Proof:** a link beside each acceptance recorded at the counter opens the signature or scan (download, no-store, nosniff). It is shown to those who serve the counter or look after customers.
- A customer accepts a version once; a file that is not a picture or a PDF is refused.
- **The counter is never held back:** shipping, paying and pickup go on whether or not the customer accepted.
- Help: the section on the terms mentions the counter (en, fr, es).

**Checks:**
1. With terms in effect, open a customer at the counter: *Not accepted* and the two ways to record it.
2. Draw a signature and choose *Record the acceptance*: the page says *Accepted … at the counter, signed on screen* with a *Proof* link.

## 102. Ninety-seventh update (2026-11-26): the Owner exports all the company's data (1 of 2)
**Database: yes.** Run the global SQL script in SSMS (migrations `CustomerTermsEmails`: three new columns on `ops.CustomerTermsDocuments`, and `CompanyDataExport`: one new table, `ops.DataExports`). Copy **Operations Web**. Version 4.0.295. **Settings:** none.

- **Correction to 4.0.293 and 4.0.294:** the columns behind *Tell my active customers by email when it takes effect* (`EmailCustomers`, `EmailCursor`, `EmailedUtc`) and the matching code in `OperationsCustomerTermsDocument.cs` were left out of those packages, so the source of 4.0.293 and 4.0.294 does not build and the database lacks the columns. This package brings both; the script adds the columns to a database that already has `CustomerTerms`.

- New tab **Company → Export your data** (`/staff/company/export`), for the **Owner only**: the tab is hidden from everyone else and the page, start and download are refused. The authenticator code is asked again to start and to download.
- **Prepare the export** queues it; a background job (`ops.exports`, every minute, one company at a time) builds one ZIP: a CSV file per table of the company's records (UTF-8, comma, one header row, dates in UTC) and a `README.txt` in the Owner's language explaining the files and columns. Column names stay as in the database.
- **Left out:** passwords, sign-in codes, keys and other secrets, the technical tables (sessions, queues, job history) and uploaded files (photos, logos, documents, signatures). A build test fails if a new column whose name looks secret is not decided either way.
- Only the company's own rows: each table is read with the company's id (or through its parent for the one table without it).
- Emails to the Owner: when the export starts, when it is ready (with a link to the page) and if it fails. One export at a time; the file is kept **7 days** and then deleted with its record marked expired. An export stuck for more than an hour is marked interrupted.
- Download: `<company>-data-<date>.zip`, sent with no-store and nosniff; each download is counted and in the history (`ops.exports.downloaded`), as are the request and the result.
- The export after the account ends, started from Control and sent by an emailed link, comes in the next update (4.0.296).
- Help: *Review your company's details* gains a section on the export (en, fr, es).

**Checks:**
1. Run the global script; sign in as the Owner and open **Company**: the tab **Export your data** is there. As any other staff member, it is not.
2. **Prepare the export** (enter the authenticator code if asked): the page says it is being prepared; the start email arrives within a minute.
3. Within a minute or two the ready email arrives; **Download the export** gives a ZIP with `README.txt` and files such as `Customers.csv` and `Shipments.csv`. `Users.csv` has no password column.
4. **History** shows `ops.exports.downloaded`.

## 103. Ninety-eighth update (2026-11-26): the data export of a company whose account ended (2 of 2)
**Database: yes.** Run the global SQL script in SSMS (migration `TenantDataExports`: one new table, `platform.TenantDataExports`). Copy **Control (Platform Web)**, **Platform API** and **Operations Web**. Version 4.0.296. **Settings:** none. Needs 4.0.295.

- **Control**, on a closed company's page (deactivated or banned): a new section **Data export** with **Prepare a data export**. Shown only to staff who may close companies (`platform.tenants.deactivate`); hidden from everyone else, and refused. Offered only within **30 days** after the account ended and when no export is being prepared or has a working link; otherwise the section says why.
- Control writes the event `platform.tenant.export_requested.v1` to its feed. Operations reads it within a minute, builds the same ZIP as the Owner's export (4.0.295) and emails a **download link** to the Owner on file (the Owner in Operations, else the owner contact in Control). The link works **7 days** without signing in, because the account is closed; only its hash is kept, each download is counted and in the history, and it allows 5 tries a minute.
- The link works while the company's site is closed: only `/data-export/...` answers; every other page still says not found. The link names its company, so it is looked up within that company only.
- Operations reports back; the section shows *Sent* (to which address, until when) or *Failed* (no Owner email on file, or another reason). Control staff never see the data or the link.
- History: `platform.tenants.export_requested`, `export_ready`, `export_failed` in Control; `ops.exports.*` in Operations.
- Help (Control): *Deactivate a company* gains a section on the data export (en, fr, es).

**Checks:**
1. Run the global script. In Control, open an active company: no **Data export** section.
2. Open a company deactivated less than 30 days ago (or deactivate a test company) and choose **Prepare a data export**: the section says *Being prepared*.
3. Within two minutes the Owner on file gets an email with a link; the section shows *Sent* with the address and the date the link stops working.
4. Open the link in a private window: a ZIP downloads. Change one character of the link: *This link has expired or is not valid.*

## 104. Ninety-ninth update (2026-11-26): the company's terms in one place, with who accepted them
**Database: no.** Copy **Operations Web**, **Operations API** and **Customer Web**. Version 4.0.297. **Settings:** none. Needs 4.0.292 to 4.0.294.

- **Settings → Terms and privacy** has two tabs. **Versions** is the page as before; the number under *Accepted by* now opens that version's acceptances.
- **Acceptances** (new) lists every customer's acceptance, newest first, 50 a page: the customer (linked to their page), the version, when, how (*At sign-up*, *On the portal*, and for those recorded before this update *At the counter, signed on screen* or *On paper*), the language, the **IP address** and the **browser** (shown short, such as *Chrome on Windows*; the full text on hover). The version links to the exact text the customer accepted, in their language. A signature or scan kept from the counter opens from *Proof*.
- Filter by **Version** (or **All versions**) and search by customer name, number or email. **Export CSV** downloads what the filter shows (up to 50,000 lines): customer, number, version, time in UTC, how, language, IP address, full browser, SHA-256 of the text. Each export is in the activity history (`ops.customer_terms.acceptances_exported`). The file is sent with no-store and nosniff.
- Both tabs need the terms right (`ops.customer_terms.manage`), as before; hidden from everyone else, and refused.
- **The counter no longer records acceptances**, and the customer's page and the counter no longer show the terms. Customers accept on the portal only (owner, 2026-11-26). Acceptances recorded at the counter before stay, with their proof, in the Acceptances tab.
- **Terms and privacy goes with the customer portal:** a plan without the portal (Lite) has no menu item, and the pages answer not found, the Owner included. Nothing is deleted.
- **Customer portal:** **Profile** shows *Terms of service*: the version the customer last accepted and the day, with *Read the terms you accepted*, which opens that exact text inside their account, even once it is replaced.
- Help: *Suspend, reactivate, close or ban a customer* (terms section) and *What your plan includes, and entering customers* updated (en, fr, es).
- **For the dev team (files no longer used; we cannot delete on the server, please delete them in git):** `src/Operations/Vixly.Operations.Web/Endpoints/OperationsCustomerTermsCounterEndpoints.cs`, `src/Operations/Vixly.Operations.Web/Components/Customers/CustomerTermsPanel.razor`, `src/Operations/Vixly.Operations.Application/CustomerTerms/OperationsCustomerTermsReaders.cs`, `src/Operations/Vixly.Operations.Application/CustomerTerms/OperationsCustomerTermsView.cs`, and the folders `UseCases/CustomerTerms/RecordOperationsCustomerTermsAcceptance`, `UseCases/CustomerTerms/GetOperationsCustomerTermsStatus` and `UseCases/CustomerTerms/GetOperationsCustomerTermsEvidence` under `src/Operations/Vixly.Operations.Application`. They still build, and nothing calls them.

**Checks:**
1. Open **Settings → Terms and privacy**: the tabs **Versions** and **Acceptances**. As a staff member without the terms right, neither is in the menu.
2. **Acceptances**: customers who accepted show with their IP address and browser. Choose a version under **Version** and **Show**: only that version's acceptances. Click a version number: the text in the customer's language.
3. **Export CSV**: the file opens in Excel with the same lines; **History** shows `ops.customer_terms.acceptances_exported`.
4. Open a customer at the counter: no terms section.
5. On the portal, sign in as a customer who accepted: **Profile** shows the version and day; *Read the terms you accepted* opens the text.

## 105. One hundredth update (2026-11-26): a cancelled subscription ends even when unpaid; the Tenants list shows each company's standing
**Database: no.** Copy **Control (Platform Web)**. The subscription and collections jobs run in Control. Version 4.0.298. **Settings:** none.

- **Fix:** a subscription cancelled at the period end now ends on its end date even while *Blocked for non-payment* or *Pending payment*. Before, it was skipped: the banner kept a date in the past ("ends on 11/5/2026"), the period stayed stuck, and the licences were never released. Subscriptions already in that state end at the next run of the subscription job (within the hour).
- **What it owes stays owed** (owner, 2026-11-26): the invoice stays open and the collections case stays open while it is unpaid, so the debt is still followed in **Collections**. The case no longer moves on its own: its emails speak of access, which an ended subscription no longer has. Paying later closes the case as *Settled*, without an "access restored" email.
- **Blocked and not cancelled:** no new period starts until it is paid (unchanged). The **Current period** line now reads *On hold since {date}: no new period starts while payment is owed* instead of a period already over.
- **Standing** (owner, 2026-11-26): the status in the Tenants list, on the home page's company list and at the top of the company page now shows where the company stands. The account comes first (*Suspended*, *Deactivated*, *Banned*), then the subscription (*Trial*, *Pending payment*, *Past due*, *Blocked for non-payment*, *Subscription ended*). *Active* now means open and in good standing. The company page adds the date the standing started.
  - The **Status** filter offers the same standings; old links such as `?status=Active` keep working.
  - Nothing is stored differently: the account status and the subscription status stay apart, with their own history.
- **Counts:** "1 open invoices", "1 invoices" and similar now read "Open invoices: 1", "Invoices: 1" throughout Control (en, fr, es).
- Help: *Find a company* explains the standings (en, fr, es).
- Checked, not a bug: the demo renewal invoice dated 10/20 for the period starting 10/5 is dated the day the demo data was loaded.

**Checks:**
1. Open **Tenants** with **Status** *Blocked for non-payment*: Dakar Transit is listed with a red *Blocked for non-payment* badge. With *Active* it is not listed.
2. Within the hour, Dakar Transit's subscription shows *Ended*. The company shows *Subscription ended*. **Billing** still shows the 84.00 USD invoice open, and its collections case is still open.
3. A blocked company that did not cancel shows *On hold since …* under **Current period**.

## 106. One hundred and first update (2026-11-27): the payment rule on a company's data (1 of 4)
**Database: yes.** Run the global SQL script in SSMS (migration `CompanyDataSettings`: one new table, `platform.CompanyDataSettings`). Copy **Control (Platform Web)**, **Platform API** and **Operations Web**. Version 4.0.299. **Settings:** none. The rule ships **switched off**.

- **The rule** (owner, 2026-11-27): while a company owes money, its data is neither exported nor deleted. An open company's Owner may export only with no invoice overdue (an invoice issued but not yet due does not block it). A closed company's export (from Control) needs every invoice paid. A credit note or a void settles an invoice like a payment.
- **Off until the terms say so.** Vixly's terms 2026.10 (§5.4) promise the export and the deletion with no condition. Turn the rule on only once a new version of the terms that says so is in effect (see the design for a suggested wording for the lawyer).
- **Control, new page Company data** (`/company-data/settings`, in the settings part of the menu):
  - **Apply the payment rule to exports and deletion** (off) and **Days to ask for the export** (30, from 7 to 90). The 30 days were fixed in code before.
  - Saving asks for the authenticator code and is in the activity history (`platform.company_data.settings_updated`).
  - Shown only to staff with the new right **Company data: settings, holds and deletion** (`platform.tenants.delete`), which the Administrator role now holds. Hidden from everyone else, and refused.
- **Control, Data export on a closed company:** with the rule on, *Prepare a data export* is refused while anything is owed, with the amount ("This company owes 84.00 USD…"). Once the account is settled, the days to ask count from that day, so a company that pays late can still get its export.
- **Operations, Company → Export your data:** with the rule on and an invoice overdue, the button is replaced by "Overdue invoices (84.00 USD) must be paid before the data can be exported." and a link **Pay the overdue invoices first** to Billing. The rule is checked again when the export is started. Control decides; if Control cannot answer, the export waits ("Try again in a few minutes.").
- New internal call `GET /internal/v1/tenant/data-export/allowance` (`PlatformDataExportAllowanceInfo`).
- Help (Control): *Deactivate a company* explains the rule and the settings (en, fr, es).
- Next: the deletion schedule in Control (2 of 4).

**Checks:**
1. Run the global script. Sign in to Control as an administrator: **Company data** is in the menu; the rule is off, 30 days. As staff without the right, it is not in the menu.
2. Leave the rule off: nothing changes for exports.
3. On a test database only, turn the rule on. As the Owner of a company with an overdue invoice, open **Company → Export your data**: the overdue message and the link to Billing. Turn the rule off again.

## 107. One hundred and second update (2026-11-27): the deletion schedule for closed companies (2 of 4)
**Database: yes.** Run the global SQL script in SSMS (migration `TenantDeletions`: five columns on `platform.CompanyDataSettings`, with their defaults, and a new table `platform.TenantDeletions`). Copy **Control (Platform Web)**. Version 4.0.300. **Settings:** none. Switched **off**: nothing is closed, scheduled or emailed until you turn it on.

- **Company data** (Control) gains **Automatic closing and deletion**:
  - **Close and delete companies automatically** (off);
  - close a company this many days after its subscription ended (30);
  - delete the data this many days after the account ends (90; never fewer than the days to ask for the export);
  - remind the Owner this many days before (7);
  - with the payment rule, keep an unpaid company's data at most this many days (365).
- **Once on, the job `company_data` (hourly, after collections):**
  - closes an open company whose last subscription ended that many days ago and was not renewed (history: *Company closed: subscription ended*; Operations is told as for any closing);
  - schedules the deletion of every closed company (deactivated or banned) and emails its Owner on file: when the account ended, the deletion date, until when the export can be asked, and, with the payment rule on, what is still owed;
  - reminds the Owner before the deletion;
  - at the deletion date: *Ready to delete*; with the payment rule on and money owed, *Waiting for payment* until the account is settled or the limit is reached;
  - cancels the deletion when the company is reopened; a later closing starts a new one.
- **A company closed long ago** is never deleted without warning: its deletion date is at least the reminder days after the day it is scheduled, and the reminder goes out at once.
- **On the company page, Data deletion** (staff with *Company data: settings, holds and deletion* only): the state, when the account ended, the deletion date, the latest date while unpaid and the amount owed, the emails sent, and **Put on hold** with a **Reason for the hold** / **Lift the hold** (authenticator code asked). A hold stops everything, the one-year limit too.
- **Nothing is deleted yet:** *Ready to delete* waits for package 3, which deletes the data in Operations.
- History: `platform.company_data.deletion_scheduled`, `_waiting`, `_ready`, `_rescheduled`, `_held`, `_released`, `_cancelled`, and `platform.tenants.closed_subscription_ended`.
- Help (Control): *Deactivate a company* explains the deletion and the hold (en, fr, es).

**Checks:**
1. Run the global script. **Company data** shows the new section, off, with 30 / 90 / 7 / 365.
2. Leave it off in production until the new terms are in effect; nothing changes.
3. On a test database, turn it on with a test company deactivated: within the hour the company page shows **Data deletion** *Scheduled* and the Owner gets the email. **Put on hold** with a reason, then **Lift the hold**.

## 108. One hundred and third update (2026-11-27): Operations deletes a closed company's data (3 of 4)
**Database: yes.** Run the global SQL script in SSMS (migration `DataDeletions`: a new table `ops.DataDeletions`; migration `TenantDeletionResults`: four columns on `platform.TenantDeletions`). Copy **Control (Platform Web)**, **Platform API** and **Operations Web**. Version 4.0.301. **Settings:** none. Still switched **off** with **Close and delete companies automatically**: nothing is deleted until you turn it on.

- **Control:** at the deletion date, a deletion that is *Ready to delete* and not on hold becomes *Deleting*, and Control asks Operations once, through its event feed (`platform.tenant.delete_requested.v1`). History: *Data deletion started*. Reopening the company no longer cancels a deletion that has started.
- **Operations, job `ops.deletions` (every minute):**
  - deletes every row that carries the company's id, and the rows that hang from them, child tables first, in batches of 2,000 rows and at most 20,000 rows a round, so the database stays responsive;
  - the list of tables is built from the database model, so a table added later is deleted without anyone remembering it; a build test fails if a company table cannot be ordered;
  - two links that point in a circle (a staff member's partner warehouse, a warehouse's manager) are emptied first;
  - kept: the deletion record itself, the sign-in keys, the job history and the feed position, which carry no company data;
  - when the rows are gone, deletes the company's whole file folder (photos, documents, signatures, logos, exports);
  - resumes where it stopped after a restart; an error is kept on the record and the next round tries again;
  - reports to Control the rows and files removed, retried until Control takes it.
- **Control, company page, Data deletion:** *Deleted*, with **Deleted on**, **Records removed** and **Files removed**. History: *Data deleted*. A repeated report changes nothing; a report for another company is refused.
- **Not yet:** Control's own clean-up (contacts, notes, devices, the *Data deleted* record) is package 4.
- Help (Control): *Deactivate a company* says what happens on the day (en, fr, es).

**Checks:**
1. Run the global script. Nothing changes while the switch is off.
2. On a test database, with a test company deactivated and its deletion *Ready to delete* (or the days shortened): within the hour it becomes *Deleting*; within a few minutes after, *Deleted* with the counts. In Operations, the company's site and its staff sign-in are gone; another company is untouched.
3. **Jobs** in Operations shows `ops.deletions` running every minute.

## 109. One hundred and fourth update (2026-11-27): Control clears its own records of a deleted company (4 of 4)
**Database: yes.** Run the global SQL script in SSMS (migration `TenantDataDeleted`: one column `DataDeletedUtc` on `platform.Tenants`). Copy **Control (Platform Web)** and **Platform API**. Version 4.0.302. **Settings:** none. Still switched **off** with **Close and delete companies automatically**.

- **Once Operations reports the data deleted**, the next run of the job `company_data` (hourly) clears what Control holds about the company:
  - **removed:** notes, change requests with their proofs, devices with their history, challenges, links and support requests, terms reminders;
  - **emptied:** the contacts (the Owner contact stays, with no name, email or phone, because one is required), the tags, the company's email, phone and address (the country stays), the registration's Owner details and consent address;
  - **retired:** saved cards (brand and last four digits stay, because card payments point to them), automatic charging and the consent email;
  - **kept:** names, code, country, tax number and dates; invoices (with their own copy of the billing details), payments, card payments, credit notes, collections, subscriptions, the acceptance of Vixly's terms and the history; the company's address (`slug`) is never given to another company.
- **The company page** shows **Data deleted** beside the name and, under **Overview**, when it happened. **Access and status** offers no move: the company can never be reopened. Profile, contacts, account manager, address correction and notes can no longer be changed; Control refuses them too.
- **No email** goes to a deleted company's emptied address.
- **Data deletion** shows **Control's records cleared** with the date. History: *Control's records of the company cleared* (`platform.company_data.cleared`).
- Help (Control): *Deactivate a company* says that Control clears its records and the company can never be reopened (en, fr, es).
- **Not cleared:** the card at the payment provider (Stripe). Remove the customer there by hand if the provider holds it.

**Checks:**
1. Run the global script. Nothing changes while the switch is off.
2. On a test database, after package 3's check: within the hour, the company page shows **Data deleted**, **Access and status** offers nothing, and **Contacts** shows the Owner contact emptied. Invoices still open with the company's billing details.

## 110. One hundred and fifth update (2026-11-27): the first invoice is issued when the trial starts
**Database: yes.** Run the global SQL script in SSMS (migration `TrialInvoices`: three columns on `platform.Subscriptions`; it also fills the due date for trials that already ended and wait for payment). Copy **Control (Platform Web)** and **Platform API**. Version 4.0.303. **Settings:** none.

- **Fixed: a company waiting for payment was read-only before anything was due.** Its first invoice now sets the day payment is required: full access until the invoice is due, then the read-only days from your collections settings, then payment required. **The pilot company whose trial ended on 11/26 gets full access back until its invoice is due (12/10).**
- **New trials:** the first invoice is issued (and emailed, with its pay link) when the trial starts, **due on the trial's last day**. The email says nothing is charged before that day. A reminder email goes **3 days before**, once, if it is still unpaid.
  - Extending the trial moves the due date; ending it early in Control makes it due at once.
  - A change made in Control during the trial keeps the trial; the invoice is voided and issued again for the new amount, same due date.
  - Cancelled or ended during the trial: the invoice is voided by a credit note (*Trial cancelled before its end*). Nothing is owed.
  - **Paid during the trial:** the trial runs to its end; the paid period starts the day the trial ends.
  - **The company adds licences or picks a dearer plan itself during the trial:** an invoice for the full first period of the new choice, **due at once**. Until it is paid the company keeps its trial licences and its trial. Once paid, the trial ends, the paid period starts that day, and the trial's invoice is voided (*Replaced by a new invoice*). Unused trial days are not added back. A decrease keeps the trial.
  - Unpaid at the trial's end: overdue the next day, then collections as usual.
- **Trials that started before this update** keep the old way: invoiced at the end with your payment terms, with full access until that invoice is due.
- **A plan bought without a trial:** unchanged.
- **Sales feed (TechOS):** unchanged. It already sends invoices and payments as separate events, so revenue counts when a payment arrives; a voided trial invoice arrives as voided. A trial invoice's service period starts at the trial's end.
- Subscription and invoice history: *paid during the trial*, *trial over, already paid*, *due date moved with the trial*. Help (Control): *Change a company's plan and licence quantity* gained **Trials** (en, fr, es).

**Checks:**
1. Run the global script. The pilot company has full access again (Operations shows no payment banner) and its invoice still shows due 12/10.
2. On a test company, start a trial: an invoice is issued at once, due on the trial's last day, and emailed. **Extend the trial** in Control: the invoice's due date moves.
3. Cancel that trial: the invoice shows *Void* with its credit note.

## 111. One hundred and sixth update (2026-11-27): .NET security update (November 2026)
**Database: no.** Copy **every site**: Control (Platform Web), Platform API, Operations Web, Operations API, Customer portal, Public site. Version 4.0.304. **Settings:** none.

**Before copying, on each server: install the .NET 10.0.15 Hosting Bundle** (`dotnet-hosting-10.0.15-win.exe`, from Microsoft's .NET 10.0 download page), then restart IIS or the server. On the build PC, install the .NET SDK 10.0.404 (Visual Studio Installer, or the same page).

- Microsoft's November 10 update fixes 17 security issues in .NET 10, ASP.NET Core and Visual Studio. The server fixes come from the Hosting Bundle; this package brings the libraries the sites carry with them to the same release: Entity Framework Core, Data Protection, configuration, hosting, health checks and cryptography move from 10.0.13 to 10.0.15. The `dotnet-ef` tool moves to 10.0.15 too.
- Two of the fixes need more than the server update. **Neither affects us:** the sign-in screens were not generated from Microsoft's Identity templates, and every password reset email goes to the address stored on the account, never to the one typed in the form. The passkey library's CBOR component was already pinned to the fixed version 9.0.24.
- **Warehouse computers running the print program:** install the .NET Runtime 10.0.15 there too (or let Microsoft Update do it). Reinstalling the print program is not required.
- No vulnerable package is left in any project (NuGet audit, all three solutions).

**Checks:**
1. On each server, `dotnet --list-runtimes` (or Apps and features) shows Microsoft.AspNetCore.App 10.0.15.
2. Sign in to Control and Operations with a passkey, and once with password plus code.
3. Control and Operations health pages are green (database reached).

## 112. One hundred and seventh update (2026-11-28): Control's sign-out no longer ends on "HTTP ERROR 405"
**Database: no.** Copy **Control (Platform Web)**. Version 4.0.305. **Settings:** none.

- **Fixed:** signing out after the session had already ended (the idle time-out on the server, a sign-out in another tab, a restart) sent you to sign-in with the sign-out as the page to return to. Signing in again then opened `/sign-out` by address and the browser showed *This page isn't working right now, HTTP ERROR 405*.
  - A sign-out whose session has already ended now goes straight to the sign-in page (with the idle message when the idle timer sent it).
  - The sign-out is never a page to return to after signing in; `/sign-out` opened by address goes to the console.
  - Signed in, the sign-out still requires the page's own security token, so another site cannot sign you out.
- Operations and the customer portal were checked: they do not have this problem.

**Checks:**
1. Sign in to Control, open a second tab, sign out in the first, then click **Sign out** in the second: you land on the sign-in page, and signing in opens the console.
2. Open `https://control.vixly.ltd/sign-out` in the address bar: you get the console (or the sign-in page), never an error.

## 113. One hundred and eighth update (2026-12-01): Operations' "Pay online" opens the payment page
**Database: no.** Copy **Operations Web**. Version 4.0.306. **Settings:** none.

- **Fixed:** *Pay online* (invoice list) and *Pay now* (change waiting for payment) on *Billing, plan and licences* did nothing. The button asked Operations for the payment link and Operations answered with a redirect to the payment site, but the page's security policy only lets its forms go to the company's own site, so the browser silently refused it.
  - The billing page now comes back with *Opening the secure payment page…* and opens it straight away; a **Continue to payment** button is there in case the browser does not.
  - Only an `https` link from Control is ever opened. The page's security policy is unchanged.
- Texts in English, French and Spanish; help *Subscription invoices* says what to do if the page does not open.

**Checks:**
1. Operations → Company → **Billing, plan and licences** → **Pay online** on an open invoice: the payment page opens with the invoice and its amount.
2. Go back: the billing page is as before.

## 114. One hundred and ninth update (2026-12-02): door pickup, step 1 (pickup areas and the Pickup calendar)
**Database: yes.** Run the global script in SSMS: it adds `ops.CollectionAreas` and `ops.TenantSettings.DoorPickupOffered` (off for every company). Copy **Control (Platform Web)**, **Platform API**, **Operations Web** and **Operations API**. Version 4.0.307. **Settings:** none.

Design: *Door pickup* (project document `door-pickup-design-2026-12-01.md`), step 1 of 3.

- **A plan feature:** Control's plan editor has a new feature, *Door pickup: pickup areas, calendar and requests*. No plan has it after the update: tick it in the plans that should sell it. The public plans page lists it.
- **Operations → Settings → Door pickup** (`/staff/settings/door-pickup`), shown only when the company's plan has the feature (otherwise the page and its menu item do not exist):
  - **Offer door pickup**, off by default;
  - **Pickup areas**: a name, the warehouse the goods go to, the postal codes (a code ending with * covers every code that starts the same way) or the cities, the pickup days and hours, the cut-off (*Book this many days before*, *Book by*, in the company's time zone), an optional limit of pickups per day, and the fee: free, per pickup or per piece, optionally free from a number of pieces, and an optional missed-pickup fee;
  - **Extra and blocked dates** on each area (a holiday, an extra Saturday);
  - an address belongs to one area only: two areas in use cannot share a postal code or a city; an area is never deleted, it is taken out of use.
- **The company's website** gains a **Pickup calendar** page (`/{language}/pickup`) and a *Pickup* link in its menu, once door pickup is offered and an area is in use. A visitor types a postal code and sees the area, the pickup hours, the cut-off, the price and the dates still open for the next eight weeks; a postal code outside every area is told so, with a link to the contact page. For now it says *To book a pickup, contact us*: booking on the portal comes with step 2.
- Rights: the settings rights (*see settings* to see, *change settings* to change).
- Help: new article *Door pickup areas and calendar* in English, French and Spanish. Its screenshots are to be captured with `build/OperationsHelpCapture` (the help screenshot tests fail until then, like the earlier ones).

**Checks:**
1. Control → Plans: the draft of a plan shows *Door pickup*; tick it on the plan of a test company and publish.
2. Operations of that company → Settings → **Door pickup**: tick **Offer door pickup**, save; create an area with a postal code, two days and a fee.
3. The company's website shows *Pickup* in its menu; typing that postal code lists the next dates; a code outside the area says it is not served.
4. A company whose plan does not have the feature: no *Door pickup* in its settings menu, `/staff/settings/door-pickup` and `/en/pickup` answer *not found*.

## 115. One hundred and tenth update (2026-12-02): door pickup, step 2 (booking on the portal, by staff, and the pickup desk)
**Database: yes.** Run the global script in SSMS: it adds `ops.CollectionRequests` (the pickups booked). Copy **Operations Web**, **Operations API** and **Customer Web**. Version 4.0.308. **Settings:** none.

Design: *Door pickup* (project document `door-pickup-design-2026-12-01.md`), step 2 of 3.

- **Customer portal → Pickups** (`/customer/pickups`), shown only while the company offers door pickup and its plan includes it:
  - **Request a pickup**: the customer types the postal code where the goods are and sees the area, its hours, the price and the booking deadline, then picks a date (a date that reached the area's *Pickups per day* shows *Full*), the time the goods are ready, the shipment they belong to (an open shipment leaving from the area's warehouse), the address, a phone for the day, the number of pieces, an optional weight, what is picked up and an optional note;
  - the price is fixed when the pickup is booked (free, per pickup or per piece, free from a number of pieces); a later change of the area's fee never changes it;
  - the list of the customer's pickups with their number (`PU` + year + number), date, hours, address, price and status; **Cancel pickup** until the area's booking deadline. After it, the customer contacts the company.
- **Operations → Door pickups** (`/staff/pickups`, Warehouse operations chapter): the pickups between two dates (the next two weeks unless chosen), for one area or all; **Move** a requested pickup to another date (any date of the area's calendar, even after the deadline) or **Cancel pickup** with a reason.
- **Book a pickup for a customer** (`/staff/pickups/new`): staff find the customer by number or email, and book on the customer's behalf (for example on the phone), with the same rules.
- **Emails to the customer**: *pickup booked*, *pickup moved* and *pickup cancelled*, in the customer's language, with a link to the portal's Pickups page. They are sent through the outbox like the other customer emails.
- **The company's website**: the Pickup calendar gains a **Request a pickup** button when the plan includes the customer portal; it opens the portal's form for the postal code typed (after signing in, the customer opens *Pickups* again: the sign-in does not bring them back to the form).
- **A new right**: *Book, move and cancel door pickups* (`ops.door_pickups.manage`). New companies get it in the standard roles *Customer service*, *Branch manager* and *Warehouse manager*. **Existing companies:** the owner or an administrator grants it in Roles to the people who handle pickups; until then only the owner and administrators see the desk.
- Plan without door pickup: the desk, the booking form, the portal pages and their menu items are hidden, and the right is withheld.
- Not yet (step 3): pickups on driver routes, *picked up* / *missed*, receiving the goods at the warehouse, the fee on the invoice, and tracking events.
- Help: new articles *Door pickups* (staff) and *Book a door pickup* (customer, shown only to customers of a company that offers it), in English, French and Spanish. Their screenshots are to be captured (`en/fr/es-door-pickups.png` for Operations, `en/fr/es-pickup.png` for the portal).

**Checks:**
1. Run the global script; check that `ops.CollectionRequests` exists.
2. On a test company with door pickup offered and an area in use: Roles → give *Book, move and cancel door pickups* to a role of yours if you are not the owner.
3. Portal (as a customer with an open shipment from the area's warehouse): **Pickups** → **Request a pickup** → type a postal code of the area → book. The customer receives the *pickup booked* email; the pickup shows in the list.
4. Operations → **Door pickups**: the pickup is listed with its price. **Move** it to another date, then **Cancel pickup** with a reason: the customer receives an email each time.
5. Operations → **Book a pickup for a customer**: type the customer number, book; the pickup appears in the desk and on the portal.
6. A company without door pickup in its plan: no *Door pickups* in the menu, `/staff/pickups` and `/customer/pickups` answer *not found*.

## 116. One hundred and eleventh update (2026-12-02): door pickup, step 3 (pickups on routes, received at the warehouse, billed)
**Database: yes.** Run the global script in SSMS: it adds to `ops.DeliveryStops` the kind of stop (every existing stop becomes a delivery), its pickup and the pieces taken; to `ops.CollectionRequests` the route, the pieces taken, the miss reason and note, picked up and received times, the invoice and *withdrawn*; and `ops.TenantSettings.DoorPickupEmails` (on for every company). Copy **Operations Web**, **Operations API** and **Customer Web**. Version 4.0.309. **Settings:** none.

Design: *Door pickup* (project document `door-pickup-design-2026-12-01.md`), step 3 of 3. Also included: the role page's heading for the door pickup right (top-up of 4.0.308, already applied).

- **Routes (Home delivery):** the desk lists **Door pickups waiting for a route** at the warehouse. A route takes the pickups **of its own date**; it can carry pickups only, or pickups and deliveries. On a planned route, pickups can be added, moved up or down and taken off (a pickup taken off, or on a cancelled route, is requested again). Once on a route, a pickup can no longer be moved or cancelled from the pickup desk or the portal.
- **At the door:** the driver (phone page) or staff from the run sheet record **Picked up** (who handed the goods over, the pieces taken, the signature and photo as in *Settings → Delivery*) or **Not picked up** with a reason: goods not ready, no one there, refused, wrong address, other. The phone keeps pickup stops without a signal, like deliveries. **Nothing is collected at the door**: the run sheet and the forms say so.
- **Back at the warehouse:** *Door pickups* → **To receive** → **Receive**. Then **Add the pieces at the counter** opens the shipment at the counter, where the pieces are weighed and labelled as for a drop-off.
- **Billing:** a shipment is not booked while it has a pickup requested, on a route or picked up and not received. When it is booked, its invoice gets a **Door pickup** line per pickup: the fee for the pieces taken, or the missed-pickup fee when the goods were not ready or no one was there (no fee for the other reasons). Receiving a pickup books the shipment if its pieces are already in.
- **The shipment's history** shows *Door pickup booked* (again with the new date when moved), *Picked up at the sender's address*, *Door pickup missed*, *Picked-up goods received* and *Door pickup cancelled* (visible to the customer).
- **Fixed from step 2:** a customer who cancelled a pickup on the portal received no confirmation email; they now get *pickup cancelled*.
- **Emails:** new switch **Email the customer as the pickup goes** in *Settings → Door pickup* (on): *on the way today* (when the route starts), *picked up*, *missed* (with a link to book again) and *received*. Booking, moving and cancelling are always emailed.
- **Desk filters:** *All*, *Not on a route*, *On a route*, *Missed*, *To receive*, *Received*. Missed and To receive look back four weeks by default.
- **Plan without door pickup:** every hour, the pickups still requested and on no route are cancelled with the reason *door pickup is no longer offered*, and their customers are emailed (job `ops.collections.withdrawals`). Pickups already on a route are finished and received normally. **A plan with door pickup but without home delivery** keeps the routes (for pickup stops); the delivery settings stay hidden.
- Help: *Door pickups* gains *On a route and back at the warehouse*; *Door pickup areas and calendar* mentions the email switch; the customer's *Book a door pickup* says how the fee is billed.
- Not built, noted in the design: the fee **paid at the door** (cash with the route's settlement), the **next departure** beside the dates on the desk, and the per-event switches under *Settings → Events* (one switch for the four progress emails instead).

**Checks:**
1. Run the global script; `ops.DeliveryStops` has a `Kind` column at 1 for every existing stop.
2. Book a pickup for tomorrow. Home delivery → the pickup is under *Door pickups waiting for a route*; plan a route for tomorrow with it. Start the route: the customer gets *on the way*.
3. Record it **Picked up** with 2 pieces: the customer gets *picked up*. *Door pickups* → **To receive** → **Receive**, then add the pieces at the counter: the shipment's invoice has a *Door pickup* line.
4. Another pickup recorded **Not picked up** (goods not ready): the customer gets *missed*; the missed fee goes on that shipment's invoice.
5. Existing delivery routes still plan, start, record and settle as before.

## 117. One hundred and twelfth update (2026-12-02): door pickup policy (cash at the door, four email switches, pieces by kind, sign-in return)
**Database: yes.** Run the global script in SSMS: it adds `ops.TenantSettings.DoorPickupNotices` (all four emails on, except for companies that had *Email the customer as the pickup goes* off: those get all four off), removes `DoorPickupEmails`, adds `DoorPickupCashAtDoor` (off), and adds `Kinds` and `PaidAtDoor` to `ops.CollectionRequests`. Copy **Operations Web**, **Operations API** and **Customer Web**. Version 4.0.310. **Settings:** none.

Design: *Door pickup* (project document `door-pickup-design-2026-12-01.md`), section 13 *As built 4.0.310*. Owner, 2026-12-02.

- **Cash at the door (company policy):** *Settings → Door pickup* → **The driver collects the pickup fee at the door** (off by default). When on, the *Picked up* form tells the driver what to collect for the pieces taken; saving issues a **Door pickup** invoice (new invoice kind) for that amount, and the route is settled only once that cash is paid in at the cashier, like delivery cash. **Not paid at the door** (checkbox): nothing is collected and the fee goes on the shipment's invoice as before. The missed-pickup fee always goes on the shipment's invoice.
- **Four email switches:** *Settings → Events* → **Door pickup emails**: *On the way today*, *Picked up*, *Missed*, *Received* (shown when the plan includes door pickup). They replace the single switch in *Settings → Door pickup*. Booking, moving and cancelling are always emailed.
- **Pieces by kind (optional):** when the company has item types, the staff booking form and the portal form offer **Pieces by kind (optional)**: a count per active item type; the pieces are then their total. Shown on the desk, the portal, the route stop and the run sheet. The price is unchanged.
- **Portal sign-in:** a customer who opens a portal page while signed out (for example the pickup form with a postal code) goes back to that page after signing in. Only portal pages are accepted.
- Help: *Door pickup areas and calendar*, *Event settings*, *Door pickups* and the customer's *Book a door pickup* updated.

**Checks:**
1. Run the global script; `ops.TenantSettings` has `DoorPickupNotices` (15, or 0 where the old switch was off) and no `DoorPickupEmails`.
2. *Settings → Door pickup*: tick **The driver collects the pickup fee at the door**. Route a pickup and record it **Picked up**: the form shows the amount; a *Door pickup* invoice is created; settling asks for it to be paid in first.
3. Record another **Picked up** with **Not paid at the door**: no invoice at the door; the fee is on the shipment's invoice when it is booked.
4. *Settings → Events*: untick *Picked up*; a pickup recorded picked up sends no email.
5. Add item types; book a pickup with 1 Barrel and 2 Box: pieces show 3 and the kinds on the desk and the route.
6. Signed out, open `/customer/pickups/new?postal=33012`, sign in: the pickup form opens.

## 118. One hundred and thirteenth update (2026-12-02): Control's menu counts ask one question at a time
**Database: no.** Copy **Control (Platform Web)** only. Version 4.0.311. **Settings:** none.

- **Fixed:** Control logged *"A second operation was started on this context instance before a previous operation completed"* from the menu counts (`NavCountPresenter`). On a page change, a menu count could be asked twice at once (the menu's new parameters, the page-change event and the 30-second refresh), and both questions ran on the same database context. A count now asks one question at a time: a second call while one runs waits for it. The counts show as before; nothing changes on screen.

**Checks:**
1. Open Control as an administrator with approvals, leads, company changes and Zelle; move between pages several times quickly. The log shows no *second operation* error and the counts stay right.

## 119. One hundred and fourteenth update (2026-12-02): credit in Back Office
**Database: no.** Copy **Operations Web** only. Version 4.0.312. **Settings:** none.

- **Changed (owner, 2026-12-02):** **Credit accounts** and **Credits to approve** move from the Front Office chapter of the menu to the top of **Back Office**. Same pages, addresses and rights; only their place in the menu changes.

**Checks:**
1. Sign in as the owner: Front Office no longer lists *Credit accounts* or *Credits to approve*; Back Office starts with them.
2. Open *Credits to approve*: the Back Office chapter is open and the item is highlighted.

