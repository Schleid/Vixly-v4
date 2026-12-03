---
slug: holds
title: Review holds and customer answers
summary: Understand why a package is held and record the supported next decision.
section: receiving-and-checking
order: 60
permissions: [ops.holds.manage]
conditions: []
routes: [/staff/holds]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Inspection/HoldsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/HoldAnswersCell.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionWorkEndpoints.cs
updated: 2026-11-11
review: ok
---

Holds explain why a package cannot continue through {brandName}'s normal workflow. One package can have several reasons at once. Read the reason and awaited action before deciding that a customer answer or a payment resolves the whole package.

## Steps
1. Open **Holds**. Choose the reason you need to work on and check the warehouse scope shown.
2. Open the parcel record where needed and compare the physical package and customer before acting. Read all its hold reasons.
3. Review the customer's answer and attached documents when offered. Accept or refuse the relevant answer using the controls available, adding a clear explanation.
4. Use **Release** only for a reason that has actually been resolved. Select the intended hold and record a useful note; releasing one reason does not resolve every other reason.
5. For unclaimed goods or a proposed disposal, read the separate decision panel and the company's policy. Approval is a separate decision and is not replaced by an ordinary hold release.

## What happens next
Review the saved result and remaining holds. Do not physically dispose of or hand over goods simply because you opened an approval panel. Follow the company's approved process and preserve the notes explaining what happened. If the necessary release action is absent, investigate the outstanding requirement rather than guessing another reason.

## Worked example
Open a held parcel and read every hold reason before deciding what to do. For a customer-question hold, read the actual question, customer answer and attachments together with the declaration. Verify that the answer resolves the requirement before using the offered release action. For an inspection refusal requiring disposal approval, keep the box in the controlled area while the separate decision is pending.

## If the next action is unavailable
One resolved question does not prove all holds are removed. Customs, identification and compliance requirements remain separate. Release and disposal are different decisions; neither should be used to make the list shorter. If the expected action is not offered, read the current hold state and required next step rather than receiving the parcel again.

## On this screen
1. Holds; 2. Unclaimed after 0 days.

[![Review holds and customer answers](/help/media/operations-v2/en-holds.png)](/help/media/operations-v2/en-holds.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
