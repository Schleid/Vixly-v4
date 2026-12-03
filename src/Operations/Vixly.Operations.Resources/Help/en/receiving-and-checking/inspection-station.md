---
slug: inspection-station
title: Check a package at the inspection station
summary: Record condition, measurements and photographs after receiving a package.
section: receiving-and-checking
order: 40
permissions: [ops.inspection.check]
conditions: []
routes: [/staff/inspection, /staff/inspection/{parcelId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/InspectionPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/InspectionCheckForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionEndpoints.cs
updated: 2026-11-11
review: ok
---

The inspection station records the physical package check at {brandName}. Use the warehouse parcel ID label, rather than assuming the carrier tracking number identifies the right box. This check records condition and measurements; a separate compliance inspection may still be required.

## Steps
1. Open **Inspection station**. Scan or type the parcel ID in **Scan the ID label**, then choose **Open**.
2. Compare the displayed package, customer and shipment with the box in front of you. Stop if the labels do not match.
3. Record **Condition** and the weight and dimensions in the units displayed. Measure the actual box rather than copying a shop estimate.
4. Add the required package photograph. Add photographs of damage whenever the package is not intact, and a label photograph where appropriate.
5. If the package needs further compliance work, use **Set aside for compliance inspection** and explain why. This does not record a completed compliance outcome.
6. Choose **Save and scan the next one**. Read the result before scanning another parcel.

## What happens next
Review any hold or inspection instruction shown. A package can be measured yet still require customer information, inspection or another release condition. Check the current record before sending it to the next station; saving measurements alone does not prove it is ready to depart.

## Worked example
For a box weighing 1 lb and measuring 8 × 6 × 4 in, enter those values only if the form displays pounds and inches. In a metric configuration, measure or convert into the displayed metric units. Choose the observed condition, add a package photo on the first check and damage evidence if required, then save. Reopen the parcel: its measurements, condition and photo link should match the box you checked. A second visit to the station shows that you are checking it again.

## If the next action is unavailable
Missing measurements or the required first photo prevent completion. The reason beside the compliance checkbox explains a referral; it is not a general inspection-notes field. If a box looks suspicious, set it aside for compliance and provide that reason. Saving measurements does not remove an unidentified-owner, customs or compliance hold.

## On this screen
1. Condition Intact Damaged Wet Opened or re-taped Contents missing; 2. Weight (lb); 3. Package.

[![Check a package at the inspection station](/help/media/operations-v2/en-inspection-station.png)](/help/media/operations-v2/en-inspection-station.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
