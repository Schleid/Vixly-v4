---
slug: training-data
title: Training data
summary: Load four weeks of practice work into a training company, and reset it after each training.
section: setting-up
order: 230
permissions: [ops.settings.edit]
conditions: [training_data]
routes: [/staff/settings/training-data]
related: [company-settings, setup-checklist]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/TrainingDataPage.razor
  - src/Operations/Vixly.Operations.Web/Hosting/Training/OperationsTrainingStory.cs
updated: 2026-12-10
review: ok
---

Training data fills a training company of {brandName} with four weeks of practice work, so every trainee has something to practise on at their own desk. It is only offered on the test site, for a company set up for training, to its administrators.

## Steps
1. Invite each trainee as usual and give them the role of the job they will do.
2. Open **Training data** and choose **Load training data**. It takes a few minutes; a bar shows how far it is and about how long is left. Keep the page open until it ends: you stay signed in meanwhile.
3. Write down the **Customer portal sign-ins**: three fictional customers trainees can sign in as on the customer portal. They are shown only this once.
4. At the end of the training, type the company's address under **Company address** and choose **Reset training data**. The work trainees did is removed and the four weeks are loaded again, with new portal passwords.

## What happens next
Every area has something in it: customers at the counter, invoices to pay and payments to verify, packages expected at the dock and one held at inspection, bundles, a flight on the way and another just landed at the hub, parcels to forward, pickups, a home delivery run, credits and a company shipment waiting for approval, tickets, bills and reports. It also has door pickup rounds, delivery runs with the driver's route, events on shipments, the company's published terms and notices, and data requests. Each trainee is asked to read the staff notice once, at their first page. The people and companies are fictional and their emails end in .invalid, so nothing is ever sent. The trainer's sheet lists each fictional customer's phone number and what to practise with them. A reset keeps the staff accounts, roles, brand, site, branches and warehouses.

## Worked example
Use the training-data page only for the intended training company. Loading practice data and resetting a training company are different actions. Before a reset, read the confirmation and verify the company identifier; the action replaces training work, so it is not suitable for a company holding real customer operations. Use the resulting training logins only for their stated practice roles.

## If the next action is unavailable
If the page lists modules missing from the company's plan, add them to the plan first: the training uses every area, so it does not start without them. Never reset a live company to make a demo match a help screenshot. If a load stopped partway, read the recorded step and result before trying again. Loading data is not completing every workflow: staff must still learn the actual reception, inspection, cashier and destination steps.

## On this screen
1. Load training data.

[![Training data](/help/media/operations-v2/en-training-data.png)](/help/media/operations-v2/en-training-data.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
