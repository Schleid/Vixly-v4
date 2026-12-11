---
slug: claims
title: Claims
summary: Handle a lost, damaged, short or late shipment from the first notice to the payout, and claim back from insurers and carriers.
section: setting-up
order: 72
permissions: [ops.claims.handle, ops.claims.approve, ops.insurance.manage]
conditions: []
routes: [/staff/claims/]
related: [insurance-setup, ticket-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimSettingsPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketPage.razor
updated: 2026-11-08
review: ok
---

**Claims** is where {brandName}'s staff handle a parcel that was lost, damaged, short or late. One incident is one claim: it holds the customer's claim against the company and the claims the company makes in turn, from its insurer, the insurer of the customer's cover, a carrier or a partner.

## Open a claim
1. Open **Claims** and, under **Open a claim**, type your company's tracking number, the shipment number or a parcel's number. With a parcel's number the claim is about that parcel.
2. Choose what happened (**Lost**, **Damaged**, **Something missing**, **Late**), the day it was found, the amount the customer claims and what they say.
3. Tick the box for the company's own claim when no customer claims: what the company asks of others goes under **What the company claims**.

From a damage or claim ticket, **Open a claim** fills in the form with the ticket's reference and words.

One claim per shipment and kind: a second one is refused, so every claim of the incident stays in one place. A claim opened after the company's deadline is accepted and marked **Late**.

## Work on it
- **Evidence** shows what is already known of each parcel (declared contents and value, weight, received damaged, photos) beside the files you add (PDF, PNG or JPEG up to 10 MB).
- **Cover found** shows whether the shipment was insured (certificate and policy) or the company's liability terms and the most they give.
- Under **Where it happened and who was responsible**, confirm the suggestion, set the **Reserve** (what the company expects to pay) and save.
- Move the claim to **Waiting for the customer** or **Under review**, or record it as **Filed with the insurer** with the insurer's claim number.
- Write to the customer, or add an **Internal note** that the customer never sees. The customer is emailed a link for each message and for the decision, never for a note.

## Decide and settle
1. Under **Decision and settlement**, choose **Accepted in full**, **Accepted in part** or **Denied**, the deductible and any depreciation or limit, the amount offered and the reason the customer sees.
2. Record the settlement: credit on account, refund or another way, the amount and a reference. The money itself goes through Finance.
3. Above the company's approval amount, or when none is set, someone who may approve claim settlements selects **Approve** first, or settles it themselves.

## Claim back and close
Under **What the company claims**, add the claims proposed from what is known (the customer's cover, the company's insurer when its own team or warehouse was responsible, the carrier that brought a parcel received damaged), or add one by hand. Record each one's claim number, notice deadline, what was received and where it stands. The earliest notice to give shows at the top. When the customer's claim is settled or denied and nothing is pending, select **Close the claim**.

## Settings
On **Insurance**, under **Claim settings**, whoever manages insurance sets the amount a handler settles alone and the days to claim each kind (blank: no deadline). Changing the amount asks you to confirm it is you.

Tick **Customers may open claims on the customer portal** to let customers open claims from a booked shipment (off by default). Either way, they follow on the portal the claims opened for them.

## On this screen
1. Tracking number, shipment number or parcel number; 2. What happened Lost Damaged Something missing Late; 3. Found on.

[![Claims](/help/media/operations-v2/en-claims.png)](/help/media/operations-v2/en-claims.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
