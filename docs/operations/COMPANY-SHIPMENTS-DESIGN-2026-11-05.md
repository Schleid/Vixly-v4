# Company shipments (internal use): design note

| | |
|---|---|
| Plane | Operations |
| Date | 2026-11-05 |
| Asked by | Owner: "galeo is sending a router for its hub, the package is sent under the manager's name but we cannot charge him for that" |
| Builds on | Slice 5C (counter), 5F (invoices, credit notes and their approval), 8 (payables and profit), the shipment cap (2026-10-29) |
| Status | **Agreed with the owner, 2026-11-05. Built 2026-11-05** (package 237, release notes §54); see section 5. **Start changed 2026-11-08** (company phone, no button; section 6) |

## 1. Decisions (owner, 2026-11-05)

| # | Decision |
|---|---|
| C-1 | **The company account.** Each company gets one customer record of its own, created automatically and named after the company ("Galeo Logistics (company)"). A company shipment is sent **from** it. The recipient is whoever receives it (the Les Cayes manager, by name and phone). Nobody's personal account is used or billed. |
| C-2 | **What the company account cannot do.** It cannot sign in and has no portal. It never appears in the customer list or a customer lookup, and is never suspended, banned or deleted. It is opened only through **Company shipment**. |
| C-3 | **At the counter.** *Company shipment* replaces the customer lookup, for staff with the new right *Send company shipments* (per warehouse). Then it works as a normal shipment: destination, recipient, service, parcels weighed and measured, declared values. |
| C-4 | **Priced, then cleared, never "free".** The invoice is issued with its normal lines, because the commercial invoice and customs need real values. It is then cleared in full as **Company use**: a credit note through the existing credit approval (5F), with the reason required. |
| C-5 | **Two people.** The person who created the shipment requests *Company use*. Someone else, holding *Approve company use* (company-wide, given by the Administrator), approves it. Nobody approves a company shipment they created or requested. Everything is recorded in the activity history. |
| C-6 | **Moves like a paid shipment.** Once cleared, it gets its tracking number and is bundled, dispatched and delivered as usual. While it waits for approval, it waits like an unpaid shipment and cannot be bundled. |
| C-7 | **Reports.** Company-use shipments are not sales: the sales and revenue reports leave them out. Profit per shipment shows them as a cost to the company (carrier cost, nothing earned). A **Company shipments** report lists them by month, with reason, requester, approver, value and cost. |
| C-8 | **Shipment cap.** Company shipments count toward the plan's shipments-per-month cap, like every shipment (owner, 2026-11-05). |
| C-9 | **Nothing else changes for the company account.** No supplies, no insurance sold to itself, no credit account, no employee discount, and no customer emails. Notices about the shipment go to the requester instead. |

## 2. Screens

- **Counter:** a *Company shipment* button next to the customer search, for those with the right.
- **Shipment and invoice pages:** a *Company shipment* badge. While waiting, they show *Company use requested by …*. Once cleared, they show *Cleared as company use by …*.
- **Credits → requests:** company-use requests are listed with their reason, for approvers.
- **Reports:** the new *Company shipments* report. Sales reports say "company shipments excluded".
- **Roles:** two new rights, *Send company shipments* (per warehouse) and *Approve company use* (company-wide).
- **Help, UI inventory and release notes** are updated with each screen.

## 3. Data

- **Customers:** `IsCompanyAccount`, with one per company (a unique filtered index), created by the global script for existing companies and at company creation for new ones.
- **Credit requests:** a reason kind `CompanyUse`.
- **Shipments:** `CompanyUse` flag, with requested/approved by and when (or read from the credit request).
- **One global SQL script**, idempotent.

## 4. Risks

- **Abuse (personal items sent as company):** two people, a reason, the monthly report, and company-wide approval only.
- **The company account showing up where customers do:** filtered out of the customer list, lookups, the portal, marketing exports and the customer count of reports. A test covers each.


## 5. As built (2026-11-05)

- **The account** is made the first time someone chooses *Company shipment*, not by the script: one per company (a unique filtered index on `Customers`, `IsCompanyAccount`). Its address is reserved and never deliverable (`company@account.invalid`); the mail sender sends nothing to an `.invalid` address. No password, no phone.
- **Rights.** *Send company shipments* (`ops.company_shipments.send`, per warehouse) is needed with the counter right; *Approve company use* (`ops.company_shipments.approve`) counts only company-wide.
- **Shipments:** `IsCompanyUse` and `CompanyUseByUserId` (who made it). **Credit notes:** a new kind `CompanyUse` (3) crediting every line for what it still holds, taxes included; refused when something was paid on the invoice.
- **Who decides:** a company-use request is listed and decided only by holders of the company-wide right, never by the person who asked (existing rule) or who made the shipment (new rule).
- **Not built here (C-9):** notices about the shipment are not redirected to the requester; the company account simply gets none. The shipment record page (on hold for redesign) has no badge yet; the counter page shows the state.
- **Reports:** sales, receivables, top and inactive customers and sign-ups leave company shipments out; the new *Company shipments* report lists them one line each.

## 6. Starting it from the company phone (owner, 2026-11-08)

Owner: "When a new company registers, the system uses the company phone to create an account for it and we apply the same rules as per the button. It is just the how to start the shipment that changes."

- **The button is gone.** On *Customer drop-off*, someone with *Send company shipments* types the company phone (as in *Company → Profile*, from Control) and chooses *Find*: the company's own account opens. Matching is the same as for customers: the number in full, or its last 7 digits or more.
- **Hidden from everyone else (C-2):** without the right, the company phone never finds the company account. With it, a customer using the same number is listed too, after the company account.
- **The account carries the company phone.** It is made at company setup (the owner invitation step, which reads the company from Control), as C-1 and section 3 first said. Companies set up earlier get it, or its phone, the first time someone with the right searches at the counter. Opening *Company → Profile* keeps the phone in step when it changes in Control (only for an account that exists).
- **Rules unchanged (C-3 to C-9).** The company account still cannot sign in, is never listed as a customer, and gets no notices: text messages now skip it explicitly, since it has a phone.
- **Not built:** finding it by the company email (the owner asked for the phone).
- Release notes §73, version 4.0.266. No database change.
