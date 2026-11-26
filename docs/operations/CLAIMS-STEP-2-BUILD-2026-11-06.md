# Claims, step 2 (staff): what was built

| | |
|---|---|
| Date | 2026-11-06 |
| Design | Slice 5B: insurance and claims (approved by the owner, 2026-10-19), section 5 and step 2 of section 7 |
| Owner request | 2026-11-06: "Claim processing module" |
| Release notes | §60 |

## What a claim is
One incident is one claim case (`OperationsClaim`, table `ops.Claims`). It holds:
- **The customer's claim against the company:** what happened (lost, damaged, something missing, late), when it was found, the amount claimed, the decision and the settlement.
- **What the company claims back** (recoveries): from the insurer of the customer's cover, the company's own insurer, a carrier or a partner. Each one has its own number, amount asked and received, notice deadline and step.

A claim with no customer is **the company's own claim**: it has recoveries only, no decision or settlement.

## Rules
- **Opening:** staff open a claim by the company's tracking number, the shipment number or a parcel's number, at a warehouse where they handle claims. With a parcel number, the claim is about that parcel.
  - Only one open claim per shipment, parcel and kind.
  - A claim opened after the company's deadline is accepted and marked *Late* (I-5).
- **Deadlines:** set per kind, in days (blank: none). Damage and something missing count from the delivery (else the pickup, else the booking). A loss or a delay counts from the booking: Vixly does not know the expected date yet.
- **Steps:**
  - Before the decision: open, waiting for the customer (customer claims only), under review, filed with the insurer (the insurer's number and the adjuster).
  - After it: decided, settled, closed.
  - When the customer writes back, the claim returns to *under review*.
- **Decision:** accepted in full, in part, or denied, with the deductible, any depreciation or limit, the amount offered and the reason the customer sees. If no amount is offered, it is the amount claimed minus the deductible and the reduction. A new amount cancels an earlier approval.
- **Settlement:** credit on account, refund or another way. It is recorded on the claim only; the money goes through Finance (design section 7). Approval (I-2):
  - A handler settles alone up to the company's approval amount.
  - Above it, or when no amount is set, someone with *Approve claim settlements* (company-wide) approves first, or settles it themselves.
- **No one is paid twice:** the case shows the amount paid to the customer, the amount recovered, and what is left on the company. A recovery the insurer pursues itself is not counted as recovered by the company.
- **Close:** only when nothing is left: the customer's claim settled or denied, and no recovery still open or filed.
- **Suggestions** (the handler confirms or changes them):
  - Responsibility: the carrier when a parcel was received damaged.
  - Proposed recoveries:
    - the customer's cover, when the shipment was insured;
    - the company's operations policy in force, when its warehouse or team was responsible;
    - the carrier that brought a parcel received damaged.
  - The notice deadline comes from the policy's notice days.
- **The cover found:** the shipment's live certificate (number, declared value, premium, policy), or the company's liability terms for the shipment's mode and the most they give for the parcels concerned.

## Rights, menu, settings
- `ops.claims.handle` (per warehouse) and `ops.claims.approve` (company-wide only).
  - Administrators hold both.
  - The standard *Customer service* role gets `ops.claims.handle` for new companies only. Existing companies give it themselves.
- Menu: *Support → Claims*. It is part of the plan's insurance module.
- *Insurance → Claim settings*, shown only to people with `ops.insurance.manage`: the approval amount (changing it asks for a fresh confirmation) and the days per kind.
- Claim numbers: `CL` + year + six digits. This is a fixed prefix, as quotes (QT) and certificates (IC) already have.

## Files
- Domain: `src/Operations/Vixly.Operations.Domain/Claims/*`; settings fields on `OperationsTenantSettings` (`ClaimApprovalLimit`, `Claim…Days`).
- Application:
  - `Application/Claims/OperationsClaimDesk.cs`: scope, find, deadline, cover, suggestions;
  - `UseCases/Claims/*`: 11 use cases.
- Storage: `OperationsClaimConfiguration` (history, files and recoveries stored as JSON); migration `20261106110547_Claims`; the global script regenerated.
- Web: `Endpoints/OperationsClaimEndpoints.cs`, `Components/Claims/*`, and `/staff/insurance/claims-settings`.
- Help: *Claims* article (en, fr, es).
- Tests:
  - domain rules: `OperationsClaimDomainTests`;
  - a web test from the first notice to closed (`Claims_FromFirstNoticeToClosed_WithTheApprovalAboveTheCompanysAmount`);
  - training data with three claims at different steps.

## Still to build (step 3)
Step 3 is being built: see `CLAIMS-STEP-3-BUILD-2026-11-08.md` (2026-11-08). The list as it stood:
- Claims on the customer portal: the customer opens a claim, adds files, follows it, reads the messages and the decision. Staff messages are already stored for it; no emails are sent yet.
- The declaration file to the insurer (CSV and PDF).
- The claims reports: loss ratio, open claims by age, recoveries.
- Opening a claim straight from a *Damage or claim* ticket.
