# Claims, step 3: what was built

| | |
|---|---|
| Date | 2026-11-08 |
| Design | Slice 5B: insurance and claims (approved by the owner, 2026-10-19), sections 5 and 6, step 3 of section 7 |
| Owner decisions | 2026-11-08: customers may open claims on the portal only when the company turns it on (off by default); the customer is emailed when staff write or decide |
| Release notes | §75 (part 1), §76 (part 2) |

Step 3 comes in three parts: 6a, claims on the portal and from a ticket (version 4.0.268); 6b, the declaration to the insurer (version 4.0.269); 6c, the claims reports (version 4.0.270).

## Part 1: claims on the customer portal

### Rules
- **The setting:** *Customers may open claims on the customer portal* (`OperationsTenantSettings.ClaimsOnPortal`), under *Insurance → Claim settings*, for people with `ops.insurance.manage`. Off by default. Saved with the other claim settings, and audited with them.
- **Opening needs:** the setting on, the insurance module in the company's plan, a **booked** shipment of the customer's own (another customer's answers "not found"), and a parcel of that shipment if one is chosen.
- **Same rules as staff:** one open claim per shipment, parcel and kind; the company's deadline flags a late claim; the claim's warehouse is where the shipment ends, else where it left; the currency is the shipment's.
- **Files:** PDF, PNG or JPEG, checked by their first bytes, 10 MB at most, 20 per claim (as for staff). A first file can come with the claim; more later.
- **What the customer sees:** the number, the kind, its step in the customer's words, the shipment and parcels, the day it was found, the amount claimed, the words; the company's messages and its own; its own files (names only); the decision with its reason, deductible, reduction and offer; the payment once settled.
- **Never shown:** internal notes, staff names, the reserve, recoveries, the insurer's reference and adjuster, the cover found, the files staff added.
- **The customer's steps:** received (open), waiting for you, under review (also while filed with the insurer), decided, paid (settled), closed.
- **Reading and answering** the claims staff opened for the customer always works, even with the setting off. A closed claim takes no more messages or files.
- **Repeat forms:** every portal form carries a key; the same form sent again opens or writes nothing more.
- **Operations down:** the portal shows *Please try again* and the customer stays signed in.

### Emails (owner: "Yes, email the customer")
- Staff write a **message** on a customer's claim, or **decide** it: an outbox message `ops.claims.notice.v1`, then an email to the customer in its language with a link to `/customer/claims/{id}` on the company's portal (`email.customer.claim_message.*`, `email.customer.claim_decided.*`).
- Never for an internal note, the company's own claim, the company's own account, or a customer no longer active.

### From a ticket
- A ticket on the *Damage or claim* topic, not resolved, shows **Open a claim** to people with `ops.claims.handle`. It opens `/staff/claims?open={reference}&about={first message}`, which fills in the open form; the handler checks it and opens the claim as usual.

### Files
- Domain: `OperationsTenantSettings.ClaimsOnPortal`; `OperationsClaimErrors.PortalClosed`.
- Application: `Claims/OperationsMyClaims.cs`, `Claims/OperationsClaimNotice.cs`, `Claims/OperationsClaimNoticeHandler.cs`; use cases `ListMyOperationsClaims`, `PrepareMyOperationsClaim`, `OpenMyOperationsClaim`, `GetMyOperationsClaim`, `WriteMyOperationsClaimMessage`, `AttachMyOperationsClaimFile`; `DecideOperationsClaim` and `WriteOperationsClaimEntry` queue the email; `GetOperationsTicket` says whether the ticket may open a claim; the portal brand carries `ClaimsOnPortal`.
- Operations API: `Endpoints/OperationsInternalClaimEndpoints.cs` (`/internal/v1/customers/me/claims`).
- Contracts: `Vixly.Contracts.Operations/Claims/*` (12 records); `CustomerPortalBrandDto.ClaimsOnPortal` (added at the end).
- Portal: `Portal/CustomerClaimEndpoints.cs`; `ClaimsPage`, `ClaimFormPage`, `ClaimPage`; *Claims* in the menu and *Open a claim* on a booked shipment, both only when the company allows it.
- Storage: migration `ClaimsOnPortal` (one column); the global script regenerated (Operations section only).
- Texts: 69 customer texts and 8 staff texts, in English, French and Spanish. Help: the staff *Claims* article (setting, ticket button, emails).
- Tests: the portal end to end (`Customer_OpensAClaim_WhenTheCompanyAllows_FollowsIt_AndNeverSeesAnothers`), the emails in the staff claims test, and `ClaimTicket_OpensTheClaimForm_FilledIn`.

### Left for later
- The portal help article on claims needs a new round of help screenshots (the portal help is checked against real screenshots).
- With the setting off, the portal menu does not show *Claims*; a customer reaches a claim staff opened through the email's link.

## Part 2: the declaration to the insurer (the bordereau)

### A fix found on the way
Design section 4: a certificate's value and premium "are fixed when it leaves". `OperationsInsuranceCertificate.MakeFinal` existed but nothing called it, so every certificate stayed provisional. Now:
- **At booking** (`OperationsShipmentBooking.TryBookAsync`): the live certificate takes the parcels' declared values and the insurance lines of the booking, in the booking's currency.
- **Booked before 2026-11-08:** the first declaration that takes them fixes them from the shipment's invoice (its insurance lines) and its parcels. One with no invoice yet waits for a later declaration.

### Rules
- **Which policies:** customer-shipments policies whose *Declarations* duty is monthly or quarterly. Others show nothing.
- **Which period:** the last month or quarter that ended, in the company's days (its time zone). Nothing is prepared before the period ends, nor for a period before the policy started. One declaration per policy and period (a unique index).
- **Which certificates:** every live certificate under the policy whose shipment was booked before the end of the period and that was never declared. A certificate goes on one declaration only (`DeclarationId`); one fixed late goes on the next. An empty declaration is kept (nothing to declare).
- **What the file says:** certificate, shipment, booked on, from, to (warehouse codes), mode, declared value, premium, currency; totals by currency; the insurer and policy; the period; when it was prepared and sent. Never the customer. CSV in UTF-8 with a header in the reader's language, amounts with a dot, dates as yyyy-MM-dd; a cell that starts like a formula is made plain text.
- **Sent:** *Mark as sent* records who and when, once.
- **Rights:** `ops.insurance.manage` to prepare and mark; `ops.insurance.view` to download.

### Files
- Domain: `Insurance/OperationsInsuranceDeclaration.cs`; `OperationsInsuranceCertificate.DeclarationId` and `Declare`; four new errors.
- Application: `Insurance/OperationsDeclarations.cs` (which certificates, the fix from the invoice, the document and the CSV), `Insurance/OperationsDeclarationDocument.cs`; use cases `PrepareOperationsInsuranceDeclaration`, `MarkOperationsInsuranceDeclarationSent`, `GetOperationsInsuranceDeclaration`; the policy page gets its declarations and the period due; booking fixes the certificate.
- Storage: table `ops.InsuranceDeclarations`, column `ops.InsuranceCertificates.DeclarationId`; migration `InsuranceDeclarations`; the global script regenerated (Operations section only).
- PDF: `Infrastructure/Documents/OperationsDeclarationLayout.cs` (QuestPDF), through `IOperationsLabelRenderer.RenderInsuranceDeclaration`.
- Web: `Components/Insurance/PolicyDeclarationsPanel.razor` on the policy page; `/staff/insurance/policies/{id}/declarations` (prepare), `.../declarations/{id}/sent`, `/staff/insurance/declarations/{id}?format=csv|pdf`.
- Texts: 29 staff texts in English, French and Spanish. Help: *Insurance products and documents* gains *Declarations to the insurer*.
- Tests: the domain rules (`Declaration_TakesFinalCertificatesOnce_OnlyAfterItsPeriod_AndIsSentOnce`); the policy test prepares, downloads, refuses a second one and marks it sent, with a shipment booked before the fix; the insured counter test books the shipment and checks the certificate against its invoice.

## Part 3: the claims reports (version 4.0.270)

- Database: no.
- Catalogue (`OperationsReportCatalog`): `claims_loss_ratio` (premiums, paid, reserved, recovered, loss ratio %; by period or warehouse; chart on the loss ratio), `claims_open` (open, 0–7, 8–30, 31–60, 61–90, over 90 days, reserve; by warehouse; as of the end date), `claims_recoveries` (claims, asked, received, outstanding; by party). All three are finance reports (`ops.reports.finance`).
- Queries: `Infrastructure/Reports/OperationsReportReaderClaims.cs`. Premiums are final certificates by booking day; paid on the settled day; reserved on the opening day for a customer's claim not settled, denied or closed; recovered on the closing day; days in each warehouse's time zone. Recoveries the insurer pursues are left out.
- Texts: 17 staff texts in English, French and Spanish. No help article (there is none for reports yet).
- Test: the staff claims test ends by reading the three reports (asked 400, received 150, paid 400, nothing open) and checks a claims handler without the finance right is refused.
