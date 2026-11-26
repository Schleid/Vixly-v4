# Licensing help update — 2026-11-19

Status: source review and localized text complete; screenshot capture and final publication verification incomplete. This is not a completed illustrated release.

The owner requested checking the licence changes in Operations and Control, updating the help and adding the related screenshots. That instruction authorizes this focused Control licensing/commercial addition without declaring the rest of H2 complete.

## Changed help

- Operations: reviewed the new owner/admin `billing-plan-and-licences` article, added the five-to-seven total-quantity example and related device help, and replaced the older device guide with current approval, reviewed release, withdrawal and lost-device blocking instructions.
- Control: added `subscriptions`, `licences-and-devices` and `releases-and-revoking`, in English, French and Spanish. They distinguish staff changes from company-requested paid-first changes, explain occupied licences and renewal reductions, and remove the outdated automatic-release allowance.
- French and Spanish revisions remain `needs-review`.
- Operations review: `operations-preview/{en,fr,es}/`; Control review: `control-preview/{en,fr,es}/`. Review copies show all articles, not actual reader authorization.

## Behavior verified from current sources

The current Operations PlanPanel, PlanChangeForms, BillingPage, LicenceTable and DeviceDetailPage were read together with the billing/read-model records and device endpoints. Control's TenantSubscription, subscription form and presenter, licensing summary, licence list and device view were checked against the subscription and release use cases and domain rules. `PlatformPlanAndLicencesTests` was read as additional evidence, not reported as a test run.

- A quantity is the desired total, not an increment.
- A company-requested increase charged now waits for its change invoice to be paid. It lapses unpaid; another change is blocked while payment is pending.
- Eligible Control staff changes follow the staff apply path immediately; reductions or term changes follow the quoted renewal timing.
- A scheduled decrease may be requested while too many devices hold licences. Actual use is checked at renewal. If still above the target, the scheduled decrease is cancelled and the Owner is emailed.
- Every company release request now goes through Control review. There is no automatic-release allowance. Ordinary pending releases keep working and holding their licence; withdrawal is available while the ordinary request is pending.
- Blocking a lost/stolen device stops its access immediately but retains the licence for review. Refusal does not free it or reactivate the lost device.
- Licence true-up at renewal retains billable occupied licences above the effective limit and drops unused excess capacity. Operations shows the effective limit without describing its internal origin.

## Checks and limits

- Control help tests: 14 passed, no failures/skips.
- Revised article bold labels match each plane's actual English, French and Spanish resources; all revised bodies meet 150–600 words before illustrations.
- Control capture host builds with zero warnings/errors. Offline rendering of its nine fictional component states passed. HTML rendering is not screenshot evidence.
- Operations capture host builds. One build reported two transient locked-file copy warnings from the agent-owned preview, then succeeded; that preview was stopped.
- Operations help tests: 81 passed, four failed. The affected device guide and owner/admin billing guide still need the required localized illustration references. Do not waive those checks or describe this as a passing final release.
- Operations review check: 306 HTML pages, 1,212 local links, 303 image references, no unresolved company tokens or broken local paths. The missing new illustrations are not certified by this link check.
- No live subscription, payment, release, block, approval or access mutation was performed.

## Screenshot blocker and remaining work

The sandbox computer-use service failed connection initialization three times (`service_info` timeout). Opening the local preview in the Codex panel was queued, not observed. The owner was asked to reopen the browser panel in this chat. No new screenshot was captured and no old illustration was presented as a screenshot of the new controls.

The read-only local fixtures are prepared:

1. Operations port 7445: `/licensing/{en|fr|es}/{billing|billing-preview|billing-waiting|billing-scheduled|billing-over-limit|device|device-waiting|device-lost}`. Actual components and explicitly fictional display records only.
2. Control port 7446: `/capture/{en|fr|es}/{subscription|licences|device}`. Actual render trees; capture subclasses suppress live loads and presenters hold only fictional display state. No business ports or actions exist.

Once browser control is available, capture only browser document pixels. Add numbered marks and localized captions for licence totals/price preview/confirmation, payment-waiting and scheduled changes, release/block/withdrawal and Control approval/refusal. Update the relevant image manifests/hashes and help references. Re-run affected help tests, export the review copies and verify images in the browser at desktop and narrow widths. Retain native review and owner acceptance as separate gates.

Builders: run the capture projects from the V4 root with isolated artifacts. Include `-p:SatelliteResourceLanguages=en%3Bfr%3Bes` so the current repository's English-only default does not remove capture languages. Control serves physical styles directly and disables static-asset discovery to avoid conflicting Blazor application assets from its project reference. Its `--export` option writes the review copy and checks fictional HTML render states; Operations retains its existing export option. Stop agent-owned previews after use.
