---
slug: support-calls
title: Support calls and outside accounts
summary: Let a call centre answer customers about one shipment at a time, without seeing their details.
section: setting-up
order: 70
permissions: [ops.support.lookup, ops.staff.edit, ops.customers.manage]
conditions: []
routes: [/staff/support, /staff/support/requests]
related: [branches-and-warehouses, ticket-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Support/SupportPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
updated: 2026-11-06
review: ok
---

A support agent answers callers about one shipment or package at a time. They never see a customer list, a full address, a full phone number or an email, and they change nothing: they open a call ticket for {brandName}'s staff.

## Set up an agent
1. Invite the agent like any staff member and give them the **Support agent** role for the whole company.
2. Open the person and, under **Outside account**, tick **This is an outside account**.
3. Choose the **End date** of the contract, the **Working days**, and the times **From** and **To** in your company's time zone. Select **Save**.

An outside account can only use **Support calls**, only on its days and hours, and until its end date. Outside them it cannot sign in, and an open session stops working.

## Take a call
1. Open **Support calls** and type the caller's full phone number. Select **Find the caller**. You see only their first name, last initial, code and whether they are in good standing.
2. Ask for the tracking number: your company's, or the carrier's (Amazon, UPS, USPS...) for a package. Select **Open**.
3. It opens only if the shipment or package is the caller's, as sender or recipient. You see where it is, holds, the destination and the amount due.
4. When the caller asks for a change, write it and select **Open a call ticket**.

A caller with no account, such as a recipient, gets the status only, with your company's tracking number.

## A ticket for the caller, with nothing found
When the caller's phone matched but no shipment or package is found under the number they give (a package not received yet, a question about their account), use **A ticket for this caller**. Choose the topic, add their reference if they give one (a carrier's tracking number, an order number) and write what they ask. Staff see the caller's account and act on it; you still see nothing more.

## What happens next
The agent chooses the ticket's topic; the department that handles that topic sees it in **Tickets** (see *The ticket desk*). Every phone and tracking number lookup is recorded in the audit log, and an agent can make at most 60 an hour.

## Worked example
An outside support worker identifies the exact customer or shipment through the supported lookup and answers only the question that view supplies. When creating an outside account, choose its intended end date and working hours and review the assigned role. Check the resulting account behavior during its permitted work period.

## If the next action is unavailable
Outside support access is deliberately narrower than a normal customer directory. Do not share an owner account to let a caller browse unrelated customer records. Expiry and work hours are actual account conditions, not notes to ignore; an unavailable session should be resolved through its account-management process.

## On this screen
1. Topic Missing or wrong package Billing and payment Pickup, delivery, recipient Damage or claim Other; 2. Open a call ticket.

[![Support calls and outside accounts](/help/media/operations-v2/en-support-calls.png)](/help/media/operations-v2/en-support-calls.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
