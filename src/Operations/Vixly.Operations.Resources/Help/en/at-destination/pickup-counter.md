---
slug: pickup-counter
title: Release packages at the pickup counter
summary: Pickup releases the actual packages to an eligible collector for your company.
section: at-destination
order: 40
permissions: [ops.pickup.release]
conditions: []
routes: [/staff/pickup, /staff/pickup/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupReleaseForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsPickupEndpoints.cs
updated: 2026-11-11
review: ok
---

Pickup releases the actual packages to an eligible collector for {brandName}. Check both the packages and the required proof before release.

## Steps
1. Open the pickup counter at the correct warehouse and find the shipment.
2. Review recipient, packages present, holds and payment status. Follow any offered billing or payment action before release.
3. The release covers the ready parcels shown at this warehouse. Check every parcel ID against its physical label before handing them over.
4. Complete the proof requested by the screen: collector type, pickup code, identity check, photograph or signature as applicable.
5. When checking identity, inspect the document but enter only the requested last four characters, never its full number.
6. Choose **Release** only after the handover checks are complete. Read the result before giving another parcel or serving the next person.

## What happens next
The release records the selected packages and proof. Missing, held or unpaid packages must not be treated as released just because other parcels were collected.

## Worked example
Marc comes to collect Ana's shipment. Find the shipment and confirm Marc is the recipient or another eligible named collector. Compare every ready parcel ID with the boxes at the counter. Resolve the offered destination billing and payment requirements, then complete the requested code, ID check, photo and signature. For identity, enter only the requested last four characters. Release only after all checks and the actual handover are ready, then review the release record.

## If the next action is unavailable
The release covers the ready parcels shown at this warehouse; it is not a way to release a missing or held box. A signature is the collector's, not the clerk's. If the form is absent, check readiness, customs, holds, storage billing and payment first. Do not copy a complete identity-document number into the last-four field.

## On this screen
1. The recipient Marc Dubois; 2. ID shown National ID card Passport Driving licence Other ID; 3. Its last 4 characters.

[![Release packages at the pickup counter](/help/media/operations-v2/en-pickup-counter.png)](/help/media/operations-v2/en-pickup-counter.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
