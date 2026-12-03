# Operations H4b: receiving, checking and counter help

| | |
|---|---|
| Date | 2026-11-11 |
| Scope | Operations Version 2, H4b only; 16 new guides in en/fr/es |
| Owner sign-off | Pending |
| Deployment | No deployment performed |

The owner provided a signed-in Operations sandbox browser and asked to continue Operations with illustrations. ADR-0023 Amendment 3 records that visual scope. Existing H4a guides and later product-owned additions remain present. The catalogue now contains 61 guides per language; this does not declare H4c, H4d or H4e complete.

## Articles and illustrations

Every guide below has a localized task-area illustration, numbered highlights/arrows, a matching caption, alternative text and a full-size image link. Complete instructions remain available without images. The 32 new French/Spanish drafts remain `needs-review`.

| Slug | Reader permission, any-of | Illustrated task area |
|---|---|---|
| receive-packages-at-the-dock | ops.receiving.receive | Reception: scan app and inspection entry |
| print-labels | ops.parcels.view | Labels-to-print list entry |
| unidentified-packages | ops.parcels.assign | Undeclared view and search |
| inspection-station | ops.inspection.check | Parcel ID and open control |
| inspection-queue | ops.inspection.perform | Compliance queue entry |
| holds | ops.holds.manage | Customer-information and shipment holds |
| parcels | ops.parcels.view | Search and all-packages view |
| incoming-packages | ops.parcels.view | Incoming list entry |
| stock-counts | ops.parcels.assign | Warehouse and start-count control |
| missing-package-reports | ops.parcels.view | New and all ticket states |
| counter-drop-off | ops.counter.serve | Customer find and next-customer controls |
| customer-screens | ops.counter.serve, ops.payments.take | Fictional screen name and add control; no pairing code |
| quotes | ops.quotes.create | Optional customer and calculation control |
| customers | ops.customers.view | Customer search |
| shipments-desk | ops.shipments.view | Shipment search, filters and export |
| change-a-shipment-service | ops.shipments.manage | Find the shipment before using its service form |

Images show task entry/action areas. They do not illustrate every populated record or certify that a business transaction completed.

## Corrections to the stage document

- Counts here concern undeclared parcels. Shelf counts and supplies counts are different workflows; the title and instructions make this explicit.
- Package tickets are visible through parcel viewing. Customer viewing alone does not open the package department. Answer/link controls are described only when offered.
- Counter, shipment-list and count-list endpoint templates have trailing slashes. Context mappings use actual mapped templates, including their customer/parcel/shipment/count detail pages where the guide applies.
- The existing customer-account-management guide claimed the customer-list route. The new general customer guide now owns list/detail context; the management guide remains a permission-filtered related topic rather than claiming the same route.
- The existing ticket-desk guide keeps the ticket-list context. Missing-package investigation is a separate guide and does not claim a generic route shared with other ticket topics.

## Privacy and capture provenance

The initial read-only review covered Home, Help, reception, scan entry, parcels, inspection, compliance queue, holds, quotes, customer drop-off, shipments, customers and customer-screen setup. Later, the owner authorized disposable training records; those actions are recorded below. No payments, signatures or pairing codes were created or changed. Language display was returned to English. Browser activity was kept within the stated inactivity window during work; a connection interruption required reopening the same site in a fresh sandbox tab, which retained sign-in.

Direct live crops failed visual alignment checks and were removed from the publication folder. Automatic approval review rejected a full-viewport live diagnostic screenshot because it could include operational/customer records. That screenshot was not taken. All published illustrations were instead captured from loopback-only fictional component pages using the sandbox browser.

`build/OperationsHelpCapture` renders actual task components with original styles and an outer capture shell. Lists are empty; the sample warehouse is fictional. The fixture has no authentication, database, real API or business POST handlers, and application-port calls throw. It uses ephemeral data protection and disables unused persistent key-ring warmup. Only browser documents are captured. No desktop, browser tabs/address bar, personal profile, real account information or live operational values appear in published images.

The 48-image manifest under `src/Operations/Vixly.Operations.Web/wwwroot/help/media/operations-v2/manifest.json` records language, guide, scene, fixture, page, crop, marked selectors and SHA-256. Numbered overlays were added from measured control positions after exporting fictional pages; original controls were not redrawn. English reception, French counter and Spanish count illustrations were visually inspected. Misaligned exports are not publication inputs.

## Checks

- Capture fixture build: passed with zero warnings/errors.
- Operations help tests: 45 passed in the first corrected run, including publication, exact labels, sources, all image hashes, denied/direct/search/context discovery, branding and anonymous HTTP gates. Context metadata was then expanded to the applicable detail routes; final verification is recorded below.
- Initial tests exposed missing route inventory and a conflicting customer route. These were corrected; the corrected run passed. No user-owned process was stopped.
- Final Operations help run after detail-route corrections: **45 passed**, zero failed/skipped. The anonymous HTTP startup tests validate the catalogue against actual mapped endpoints.
- Targeted architecture help/publication, file organization and UI rules: **812 passed**, zero failed/skipped.
- Browser help-body matrix: **96/96 passed** (16 guides × en/fr/es × 1280px/375px). Localized images loaded, full-size links matched, fictional branding rendered and there was no document-level horizontal overflow. Report: `build/OperationsHelpCapture/browser-verification.json`. The capture shell omits staff navigation, so this does not certify the entire workbench layout.
- The final image overlay layout was visually checked after shortening its arrows to avoid crossing page headings. Published images contain only fictional task areas.

## Remaining gates

- The owner authorized disposable training deliveries, parcels and counter shipments on 2026-11-11. The live walkthrough is in progress; the results below distinguish completed actions from outstanding checks.
- Native French/Spanish review remains required before release.
- Owner stage sign-off is pending, following HELP-PLAN. H4c money, H4d dispatch/destination and H4e team/integrations/reports remain separate unfinished stages. Existing early articles in those sections are preserved.

## Authorized training walkthrough, 2026-11-11

- Owner approval: disposable training deliveries, parcels and counter shipments on the supplied demo.
- At FLL, selected No label to prevent any physical printing. Named-carrier inputs were verified from visible DOM and the scan handler before opening the UPS training delivery.
- Scanned fictional tracking `HELP-TRAIN-20261111-001`. The page confirmed one package, newly assigned parcel ID `PK26000055`, and the expected unidentified result. No existing customer parcel was used or altered.
- The Other carrier action calls `window.prompt`, which the sandbox does not support. No Other-carrier delivery was created.
- Automatic approval review initially rejected opening a UPS delivery while inputs were uncertain. After verifying the selected warehouse, printer and named-carrier handler, the authorized action succeeded.
- The optional repeat-scan check was rejected by automatic approval review as another live mutation and was not performed. This is not a verified duplicate-scan result.
- The owner accepted the delivery-close confirmation after browser control timed out. The closed page confirmed receipt **WR26000005**, with the instruction to print the receipt and obtain the driver's signature. Neither printing nor signing was performed.
- Opened the inspection record for training parcel PK26000055 and verified its normalized tracking number `HELPTRAIN20261111001`, unidentified status, condition/measurement controls and first-inspection package-photo requirement.
- After explicit owner approval, uploaded the clearly marked TRAINING ONLY placeholder as its Package image and saved an Intact inspection with synthetic values of 1 lb and 8 × 6 × 4 in. The station confirmed `PK26000055 checked.` Reopening showed Check again and persisted values; parcel details showed the Package image link and separate Checked, Photo added and Condition recorded history entries. No physical goods were inspected.
- The compliance checkbox remained off. The explanatory text entered in its Why field did not persist as a general inspection note; that field must not be described as a general-purpose note. Saved the parcel's label name as `TRAINING ONLY - no physical goods` and sender as `Help walkthrough - synthetic test parcel` so the disposable record remains clearly identified. The page confirmed label details were recorded. The parcel remains unidentified/on hold, with no customer assignment or shipment.
- Local evidence: `artifacts/operations-help-v2/training-inspection-saved.jpg` and `training-parcel-verified.jpg` (browser documents showing this disposable record only; not published wiki assets). Owner assignment, counting and counter shipment creation remain pending.
