---
slug: licences-and-devices
title: Review a company’s licences and devices
summary: Read licence use, pending devices and release requests before advising a company.
section: licences-and-devices
order: 10
permissions: [platform.licensing.view]
conditions: []
routes: [/devices/{DeviceId:guid}]
related: [company-page, releases-and-revoking, subscriptions]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Licensing/TenantLicensing.razor
  - src/Platform/Vixly.Platform.Web/Features/Licensing/TenantLicenceList.razor
  - src/Platform/Vixly.Platform.Web/Features/Licensing/DeviceView.razor
updated: 2026-11-19
review: ok
---

Use a company's **Licensing** section in Control to understand which devices occupy its Vixly licences. Start from the correct company page and compare its identity with the support request.

## Read the list
1. Check **Licences**: licences occupied and licences bought are different counts.
2. Review new device requests and **Releases under review**. A pending new device does not occupy a licence.
3. In **Licences**, review occupied licences first, free licences next, and then requested or ended devices.
4. Open the device name to inspect its number, kind, status and last use. An old last-use date is a reason to investigate, not proof that the device can be removed.

## Understand occupied licences
An active device occupies a licence. A normal release request also occupies one while the device continues to work. A lost or stolen device can already be blocked while its licence remains occupied pending review. Do not promise a free licence from the request count or the blocked status alone.

## Example
A company bought five licences. Four devices are active and one device is awaiting release. All five licences remain occupied. Approving another device requires a licence to become genuinely free or the company to purchase usable capacity. Company owners and administrators approve their new devices in Operations; Control reviews release requests.

If a reduction is scheduled for renewal, compare its target with devices still occupying licences. Asking for release is not completed release. Consult the subscription and release guides before telling the company its reduction will apply.
