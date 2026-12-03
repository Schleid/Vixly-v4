# Employee discounts by level: design note

| | |
|---|---|
| Plane | Operations |
| Date | 2026-11-05 |
| Asked by | Owner: "offer leveled discount to our employees too for their personal shipments … a settings that only administrator decides on" |
| Builds on | Slice 4 (pricing), 5F (invoices; each line already has a discount), roles (2026-10-29) |
| Status | **Agreed with the owner, 2026-11-05. Built 2026-11-05** (package 238, release notes §55); see section 5 |

## 1. Decisions (owner, 2026-11-05)

| # | Decision |
|---|---|
| E-1 | **Administrators only.** Switching it on, defining the levels and the monthly caps, and choosing each employee's level need a new company-wide right, *Manage employee discounts*. It is given only with the Administrator role. Nobody else sees these settings. |
| E-2 | **Levels.** The company defines its own levels (for example Level 1 at 10%, Level 2 at 25%, Level 3 at 50%). Each level has a name, a percentage and a **monthly cap**, set by administrators, as a maximum discount amount per calendar month in the company's currency. A change applies from the date chosen, like prices. A level in use is retired, never deleted. |
| E-3 | **Per employee.** An administrator decides for each employee: no discount, or a level (owner: "the feature is offered per employee"). |
| E-4 | **The employee only.** The employee links their own customer account to their staff profile, and an administrator confirms the link. The discount applies only when that account is the **sender**. Family and other accounts never get it (owner, 2026-11-05). |
| E-5 | **What it covers.** Freight and the company's own fees. It never covers taxes, insurance, third-party or destination charges, or supplies. It is applied on each eligible invoice line's discount (lines already carry one), and the invoice notes *"Employee discount, Level 2 (25%)"*. It is never added to an issued invoice afterwards. |
| E-6 | **The cap.** The month's discount so far plus this invoice's must stay within the level's cap. Once the cap is reached, the rest of the invoice is at the normal price, and the invoice says so. |
| E-7 | **Separation.** An employee cannot create, invoice or take payment for a shipment from their own linked account. A colleague serves them. Nobody gives or changes their own level. |
| E-8 | **Ends with the job.** A suspended or removed employee's discount stops at once, and their customer account becomes an ordinary one. |
| E-9 | **Reports.** An administrators' report shows each employee's discounted invoices by month, against the cap. |
| E-10 | **Not with other prices.** A shipment at a special quote or a customer rate card takes the better of the two, never both. |

## 2. Screens

- **Settings → Employee discounts** (administrators): on/off, the levels (name, percentage, monthly cap, from date).
- **Staff → a person:** *Employee discount*: none or a level, with their linked customer account (to link, or to unlink).
- **Counter and invoice:** *Employee, Level 2* shown with the sender, and the discount on the lines. A notice explains when the clerk is the employee (E-7).
- **Reports:** the employee discounts report.
- **Help, UI inventory and release notes** are updated with each screen.

## 3. Data

- **New tables:**
  - **EmployeeDiscountLevels:** name, percent, monthly cap, from date, retired.
  - **EmployeeDiscounts:** staff user, customer account, level, given by and when.
- **Invoices:** the level applied and the amount, kept on the invoice, for the cap and the report.
- **Settings:** `EmployeeDiscounts` on/off.
- **One global SQL script**, idempotent.

## 4. Risks

- **A self-serving administrator:** the only Owner-proof rule is E-7. Giving levels is recorded in the activity history. The Owner can also see every grant in the report.
- **Cap races** (two invoices at the same moment): the month's total is read and written in one transaction with the invoice, as the credit book does.

## 5. As built (2026-11-05)

- **One page for everything (E-1, E-3, E-4):** *Settings → Employee discounts* holds the switch, the levels and the grants. An administrator gives a level by choosing the employee and entering the code of their own customer account (the employee gives the code); there is no link to confirm on the staff page. One account per employee and one employee per account (unique indexes). The administrator is never listed among those they can give a level to, and the rule is also kept in the domain.
- **Levels (E-2):** name, percent (above 0, at most 100, two decimals) and monthly cap; at most 20. A change applies from the next invoice; there is no from-date. A retired level gives no more discount and cannot be given; nothing is deleted.
- **Applied when the invoice is issued (E-5):** on lines of the freight kinds and the company's own fees that are taxed and carry no other discount. Each line gets its share and the last line takes the rest, so the total is exact to the cent. The invoice keeps the employee, level name, percent, amount and whether the cap stopped it.
- **The cap (E-6):** kept on the grant as the month and the amount used so far, counted in the company's time zone. The grant row has a version, so two invoices at the same moment cannot both use the same room: the second save is refused as a conflict and the clerk saves again. When nothing is left, the invoice still records the level with 0 and says *up to the month's cap*.
- **Separation (E-7, E-8):** refused when the person serving is the employee of that account: starting a shipment, adding a parcel and taking a payment. A suspended or removed employee gets nothing; the grant stays and shows as *Stopped*.
- **Other prices (E-10), changed:** a customer card or a special price on the shipment stands and no employee discount is added; there is no "better of the two".
- **Report (E-9):** *Employee discounts* (Finance), shown and run only with *Manage employee discounts* (a report can now name its own right).
- **Not built here:** an *Employee, Level* badge on the counter; the invoice page and PDF show the discount.
