# Hub bundles and deconsolidation at the hub: design note

| | |
|---|---|
| Plane | Operations (and Customer, for the events it sees) |
| Date | 2026-11-05 |
| Asked by | Owner: "add a service area for each hub … this should prevent human routing error" |
| Builds on | Slice 4C (destinations, *Served through*), 6A/6B (bundles, repack boxes, dispatch), 7A (arrivals, discrepancies, onward from a hub) |
| Status | **Agreed with the owner, 2026-11-05** (section 7 answered). **Built 2026-11-05** (package 236, release notes §53); see section 8 |

## 1. The owner's model (2026-11-05)

- **A hub is where a package lands once it leaves customs:** there it is sorted, then forwarded to its town, or made ready when the hub itself is its final destination.
- **A town is always attached to a hub, never to another town.** There are no chains.
- **A bundle to a hub can carry small bundles and loose packages:** for example, FLL → Les Cayes holds a Miragoâne bundle, a Petit-Goâve bundle and a few loose packages for Jérémie. It can also carry loose packages only, which the hub sorts and bundles for their towns.
- **A package's final destination is the warehouse its shipment is booked to.** It is the town when that town has a warehouse, and otherwise the hub, where the customer collects or from where the package is delivered.
- **Goal:** prevent routing errors. A Gonaïves package (Cap-Haïtien hub) is refused in an FLL → Les Cayes bundle.

Industry terms: a *master consolidation* (bag-in-bag) to a gateway, *deconsolidated* at the gateway. Inner bags are *cross-docked* unopened; loose pieces are sorted and re-bagged.

## 2. What Vixly has today

- **Served through** (warehouse settings, 4C): a warehouse may name the warehouse that serves it. Chains are allowed today, and loops are refused.
- **A bundle has exactly one destination** (a warehouse, or a country for home delivery without one). Any package for another destination is refused. A Miragoâne package is refused in an FLL → Les Cayes bundle today, as a Gonaïves one is.
- **Through a hub (7A, R-11):** an FLL → Miragoâne bundle rides to Les Cayes, passes through unopened and continues on an onward dispatch.
- **Not possible today:**
  - a bundle inside a bundle;
  - re-bundling a package once it has arrived somewhere: bundling accepts packages only between *booked* and *manifested*;
  - a package arriving at a hub that is not its final destination would wrongly be marked *arrived at the destination warehouse*.

## 3. Decisions proposed

| # | Decision |
|---|---|
| H-1 | **Hubs and towns.** A warehouse with the *dispatch hub* role is a hub. Every other destination warehouse names its hub in *Served through*, and only a hub may be named there. A hub is served through nobody. *Served through* stays optional for a warehouse that is reached directly. Saving a chain is refused from now on (see section 6 for existing data). |
| H-2 | **A hub's service area** is the hub itself plus every warehouse served through it. |
| H-3 | **Two kinds of bundle.** *Destination bundle*: today's bundle, with one destination, unchanged. *Hub bundle*: new, addressed to a hub's area. It is chosen when the bundle is created ("Les Cayes area"), from the warehouse that builds it (FLL). |
| H-4 | **What a hub bundle accepts:** (a) a loose package whose booked destination is in the area, and (b) a **closed** destination bundle whose destination is in the area. Anything else is refused with the right hub named: *"This package goes to Gonaïves, served through Cap-Haïtien: it does not belong in this bundle."* The other rules apply as today to loose packages: same service, paid, items complete, at this warehouse. A small bundle is checked against the hub bundle's service too. |
| H-5 | **One level only.** A hub bundle holds destination bundles and packages. A destination bundle never holds a bundle, and a hub bundle never goes inside another bundle. Repack boxes stay as today, inside either kind. |
| H-6 | **Taking out.** A small bundle or a package comes out of the hub bundle until the hub bundle is closed, as packages do today. |
| H-7 | **Weight and cost.** A hub bundle's weight and measures are entered when it is closed, like any bundle, and include what is inside. The carrier cost of the leg the hub bundle travels (FLL → Les Cayes) is shared by the hub bundle. Each small bundle carries its own later legs (Les Cayes → Miragoâne). Profit per shipment follows the bundles its packages travelled in. |
| H-8 | **Dispatch.** Only the hub bundle goes on the FLL → Les Cayes dispatch; the small bundles ride inside it. Its manifest lists the small bundles and loose packages inside. A hub bundle is always received at its hub, never sent onward unopened. |
| H-9 | **Arrival at the hub (deconsolidation).** Scanning the hub bundle receives and opens it. Then each item is scanned: **a small bundle** is marked *at Les Cayes, to forward* and stays closed; **a loose package for Les Cayes** arrives and becomes ready (customs as today); **a loose package for another town** is marked *in transit at Les Cayes* and waits on **To forward**. Finishing lists anything not scanned as missing, and anything extra is noted, as today. |
| H-10 | **To forward (new list at the hub).** It shows the small bundles and loose packages waiting at the hub, grouped by town. Hub staff build destination bundles from the loose packages (Les Cayes → Jérémie, same scan check, packages accepted although they have already arrived at the hub) and put those bundles, and the small bundles that arrived closed, on dispatches to their towns. |
| H-11 | **What the customer sees:** *Departed* FLL, *In customs*/*Cleared* at the hub where it clears customs, *In transit at Les Cayes* for a forwarded package, then *Arrived* and *Ready* at the town. Never *arrived at the destination* at the hub unless the hub is the destination. Each event appears once. |
| H-12 | **Customs.** Recorded at the hub on what has arrived (7A), on the hub bundle as a whole or on one small bundle. A held package is not forwarded or made ready until cleared, as today. |
| H-13 | **Who.** Building and closing hub bundles: *manage bundles* at the origin warehouse. Receiving: *receive dispatches* at the hub. To forward and onward bundles: *manage bundles* or *fill bundles* at the hub. Onward dispatches: *manage dispatches* at the hub. Each right is per warehouse, as today. |
| H-14 | **Labels.** A hub bundle's label names the hub and "area". A small bundle's label names its town, so it is readable when it comes out at the hub. |
| H-15 | **Delivered together.** Packing (H-3 to H-8) and deconsolidation (H-9 to H-12) ship in one release. Today's destination bundles keep working unchanged, so the company starts using hub bundles when it chooses. |

## 4. What changes for each screen

- **Settings → Locations → warehouse:** *Served through* offers hubs only. A hub cannot name one.
- **Bundles → New bundle:** the destination list adds "{Hub} area" entries next to the warehouses.
- **Bundle fill page:** for a hub bundle, the scan field accepts small bundle numbers as well as packages. The page lists both and shows the area's towns.
- **Dispatch page and manifest:** show what is inside each hub bundle.
- **Arrivals → receive:** a hub bundle opens on its first scan. Small bundles and loose packages are scanned in as above, and each scan says *ready*, *to forward* or *small bundle to forward*.
- **New: To forward** (`/staff/forward`), per hub: what waits, by town, with buttons to start a bundle for a town and to add closed bundles to a dispatch.
- **Discrepancies:** missing or extra small bundles are listed like packages.
- **Help, UI inventory and release notes** are updated with each screen.

## 5. Data

- **Bundles:**
  - `Kind` (Destination, Hub);
  - `HubWarehouseId` (the area, for a hub bundle);
  - `ParentBundleId` (the hub bundle a small bundle travels in);
  - `ArrivedAtHubUtc` / `ForwardedUtc` for a small bundle at the hub.
- **Parcels:** a *to forward at hub* state, reached on arrival at a hub that is not the final destination. It is used by To forward and by bundling at the hub.
- **One global SQL script**, idempotent: the new columns, nothing removed. Every existing bundle is a destination bundle.

## 6. Existing data and risks

- **Chains already saved:** none expected (Galeo has one hub). The script lists any warehouse served through a non-hub, and the settings page then asks the company to fix it. It is never changed silently.
- **A small bundle opened by mistake at the hub:** opening is allowed (H-9 keeps it closed by default). Its packages then go on To forward like loose ones.
- **A hub bundle sent onward unopened:** refused (H-8). A hub bundle always ends at its hub.
- **Performance:** the area of a hub is read once per request from the remembered warehouse list (P-3), so no extra queries are needed per scan.

## 7. Owner's answers (2026-11-05)

1. **Where a hub bundle is built:** at any warehouse with the *receiving* role.
2. **Forwarding from a hub:** always in a bundle, even a bundle of one package, so every leg has a scan and a weight.
3. **A small bundle for the hub itself** (a Les Cayes bundle inside the Les Cayes area bundle): allowed, and opened on arrival like any bundle that ends there.

## 8. As built (2026-11-05)

- **Data.** A hub bundle's destination warehouse is its hub, so dispatch, arrival and customs treat it as a bundle that ends at the hub; there is no separate hub column. Bundles: `Kind` (0 destination, 1 hub) and `ParentBundleId`. A small bundle's arrival at the hub uses the bundle's existing arrival fields. Parcels: `ForwardUtc` (waiting at the hub to go on) and `HubBundleId` (the hub bundle it came in loose, kept as history for the first dispatch's manifest and customs).
- **H-1.** Saving a warehouse refuses a hub that names a hub, and a town that names a hub that is itself served through another (`ops.destinations.hub_chain`). A hub keeps its hub role while towns are served through it (`ops.destinations.hub_in_use`). The global script ends with a check listing any warehouse served through a non-hub.
- **H-5, refined.** A repack box goes loose into a hub bundle only for the hub itself; for a town it goes into that town's bundle first, so it comes out at the hub whole.
- **Section 6, refined.** At the hub, scanning a parcel that is inside a closed small bundle for a town receives that small bundle closed (it is not opened by mistake). A small bundle for the hub itself is opened as answer 3 says.
- **H-9.** A loose parcel for a town gets the *in transit* event at the hub; its milestone stays *arrived in the destination country* (milestones never go back), so the customer sees *In transit at Les Cayes*, then *Arrived* and *Ready* at the town.
- **H-10.** The bundles desk's *ready to bundle* groups include the parcels waiting at the hub too, so a town's bundle can be started from either page.
