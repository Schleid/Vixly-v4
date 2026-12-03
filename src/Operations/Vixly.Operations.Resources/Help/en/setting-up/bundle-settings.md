---
slug: bundle-settings
title: Bundle settings
summary: Bundle settings define the choices your company uses when preparing grouped freight.
section: setting-up
order: 170
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/bundles]
related: [company-settings, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/BundleSettingsPage.razor
updated: 2026-10-25
review: ok
---

Bundle settings define the choices {brandName} uses when preparing grouped freight. Review the names and working method with the team that packs and dispatches goods. These are company defaults, not an instruction to load a particular shipment or close an existing bundle.

## Steps
1. Open **Bundle settings** and review the current form before editing.
2. Check **Bundle types**. Keep the entries aligned with the physical bundle types your company uses and follow the field’s displayed format.
3. Under **When a bundle reaches its target**, read the available target rules and select the intended one if editing is available.
4. Under **Consolidated shipments**, review each method and its explanatory hint before choosing the company’s method.
5. Choose **Save** when shown and check the result before leaving.

## What happens next
Reopen the page to confirm the recorded values. Changing these settings does not place packages into a bundle, repack them into boxes or dispatch freight. Those steps happen in their operational screens. If you are reviewing a read-only form, record the current choices for your work without expecting the page to save a change.

## Worked example
Define packing types using the words staff see on physical units, such as box, sack or pallet, and choose how reaching a target should be handled. Review the company method for consolidated shipments: keeping parcels together and repacking are different operations. Save before creating the next bundle and inspect its offered type and size choices.

## If the next action is unavailable
A target is not the actual packed gross weight. Settings do not retroactively reopen a closed bundle or move parcels between containers. Removing all type names means new bundles have no type; it is not a way to erase the physical distinctions on units already packed.

## On this screen
1. Bundle types; 2. Warn and accept the parcel; 3. Refuse the parcel.

[![Bundle settings](/help/media/operations-v2/en-bundle-settings.png)](/help/media/operations-v2/en-bundle-settings.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
