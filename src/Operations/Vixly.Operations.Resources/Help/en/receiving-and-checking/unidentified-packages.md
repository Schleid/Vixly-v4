---
slug: unidentified-packages
title: Identify a package nobody announced
summary: Read the physical label and verify the owner before assigning a received box.
section: receiving-and-checking
order: 30
permissions: [ops.parcels.assign]
conditions: []
routes: [/staff/parcels/unidentified]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/UndeclaredLabelPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsParcelEndpoints.cs
updated: 2026-11-11
review: ok
---

An unidentified package reached {brandName} without enough information to match its owner. Its presence in the warehouse does not establish who may claim it. Use the physical label and the verification choices offered on the package page; a similar name or tracking suffix alone is not a safe reason to give it to someone.

## Steps
1. Open the unidentified parcels view and find the physical package using its warehouse ID or tracking number.
2. Open its record. Compare the box, carrier label, warehouse and shelf before entering anything.
3. Record the name, customer code and sender visible on the carrier label using the label-information form. Save only what the label actually says.
4. Under **Give to a customer**, enter the verified customer's code. Read **The customer gave** and choose the verification that was actually provided.
5. Check the customer and package once more, then choose **Give the parcel**.

## What happens next
Review the updated owner, shipment association and any remaining holds. Assigning an owner does not supply the customer's contents declaration or onward instructions. If the proof is insufficient, leave the package unidentified and follow the company's investigation process rather than guessing a customer.

## Worked example
A label says C00001 but nobody announced the tracking number. Open the physical parcel's record, copy the name, mailbox code and sender from the actual label, and save those label details. Before assigning the parcel, verify the customer's claim using one of the offered proofs, such as the carrier tracking number. Enter the verified customer code and select the proof they supplied; assigning changes ownership, while merely saving label text does not.

## If the next action is unavailable
Do not infer ownership from a similar name or another customer's tracking number. If the customer cannot prove the parcel is theirs, leave it unidentified in its designated storage area. Search the received parcel before creating any new record; an announcement received later does not justify receiving the physical box twice.

## On this screen
1. Customer code; 2. The carrier tracking number; 3. Give the parcel.

[![Identify a package nobody announced](/help/media/operations-v2/en-unidentified-packages.png)](/help/media/operations-v2/en-unidentified-packages.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
