# Manager reports: arrivals, pickups, deliveries, activity by warehouse (design, 2026-11-07)

| | |
|---|---|
| Plane | Operations |
| Asked by | Owner, 2026-11-07: "we don't have reports on delivery, arrivals both global and selective… which reports we need… from a warehouse manager and branch manager standpoint" |
| Builds on | Slice 11 reports (`OperationsReportCatalog`, `RunOperationsReport`, scheduled exports); the place rule of [who sees what](WHO-SEES-WHAT-2026-11-07.md) |
| Status | **Agreed and built (2026-11-07), package 259.** See section 6 for what differs from the design |

## 1. What exists

*Activity* counts parcels per day (received, inspected, holds opened, departed, arrived, ready, picked up, delivered, delivery failed) for one warehouse or the sum of all warehouses covered. It has no lists, no warehouses side by side, and no reasons. Nothing else covers arrivals, pickups or deliveries.

## 2. The rules shared by all four

- **Place:** the warehouses the person covers with the report right (operations reports). A warehouse manager gets their warehouse; a branch manager gets every warehouse of the branch; the company sees all. As every report today.
- **Cut:** one warehouse, or every warehouse covered. Where it makes sense, "by warehouse" shows them side by side (a branch manager's comparison).
- **Days:** the usual day range in each warehouse's own time zone; export to CSV and Excel, and scheduled emails, as every report.
- **Staff names (owner: yes):** the clerk who released and the driver, only within the person's own warehouses. Customers appear by shipment number and the collector's name, as on the counter pages (no phone or email in the report).
- **No database change.** Everything is read from what is already recorded.
- **Money** (storage billed, cash) only with the finance reports right, as on every report.

## 3. The four reports

### R-1 Arrivals (new)
One line per dispatch that arrived at the warehouse in the days chosen: date and time, warehouse, dispatch number; parcels expected, received, **missing**, **extra**, discrepancies still open; **hours from arrival to ready** (median). By warehouse: one line per warehouse.

### R-2 Pickups (new)
Per day (or per warehouse): became ready, collected, storage billed, and **waiting now by age**: 0–7, 8–14, 15–30, over 30 days. **Releases** (its own report): one line per release: when, where, shipment, collected by, **released by**, parcels, code checked.

### R-3 Deliveries (new)
Per driver (or warehouse, or day): routes, stops, **delivered**, **failed**, **delivered on the first try (%)**, cash collected, handed in, **not handed in**. **Failures** (its own report): reason and how many.

### R-4 Activity, by warehouse (change)
The existing *Activity* gains the cut **By warehouse**: one line per warehouse for the whole range. Nothing removed.

## 4. Who sees which

| Report | Right | Warehouse manager | Branch manager | Company |
|---|---|---|---|---|
| Arrivals | Operations reports | own warehouse | each warehouse of the branch | all |
| Pickups, Pickup releases | Operations reports (storage amounts need Finance reports) | own | branch | all |
| Deliveries, Failed deliveries | Operations reports (cash columns need Finance reports) | own | branch | all |
| Activity by warehouse | Operations reports | own (one line) | branch, side by side | all |

## 5. Tests

A warehouse-scoped person sees only their warehouse; the numbers on a known story; the finance columns hidden without the finance right; the export carries the same lines.

## 6. As built (package 259, 2026-11-07)

- **Five reports, not two tables per report.** A report has one table of fixed columns, so the release list and the failure reasons are their own reports: *Arrivals*, *Pickups*, *Pickup releases*, *Deliveries*, *Failed deliveries*; and *Warehouse activity* gains *By: Warehouse*.
- **Cuts.** Arrivals: by dispatch (default) or warehouse. Pickups: by day (default) or warehouse. Deliveries: by driver (default), warehouse or day. Two cuts added: *Dispatch*, *Driver*.
- **Pickups, waiting now:** shown per warehouse and in the totals. By day, the waiting columns stay empty (it is today's picture, not a day's).
- **Pickup releases:** the line reads "date time · warehouse · shipment · collected by (name recorded) · released by (clerk)". The ID kind and the kind of collector are left out: a report line holds plain text, and those words would not be translated.
- **Not read from warehouse codes on tracking steps.** Found while building: the steps recorded at the destination (departed, arrived, ready, picked up, delivered, delivery failed) carry no warehouse code. Arrivals use the dispatch's receiving warehouse and the parcels' steps after it left; pickups use the parcels' ready date and the releases; deliveries use the routes. Right for the past too.
- **Fixed in package 260 (owner, 2026-11-08, for Vixly BI):** every step at a warehouse now records its code; past steps stay as they are. Was: because of those missing codes, *Warehouse activity* shows 0 in six of its nine columns and *Days in the warehouse* has nothing to show. Fixing it means stamping the warehouse code on every step from now on (one place, the tracker); past steps cannot be changed (the tracking history is append-only).
- **No help article** on reports exists yet, so none was updated.
- **Tests:** the pickup story (an arrival, a release by the person named, a person given the reports right at the origin who sees none of it, one at the destination who sees it) and the delivery story (two routes, three stops, one delivered on the first try, failures "No one at home" and "Other").
