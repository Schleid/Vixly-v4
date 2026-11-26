---
slug: releases-and-revoking
title: Decide a device release or revoke access
summary: Review every release request, record a reason and distinguish freeing a licence from stopping access.
section: licences-and-devices
order: 20
permissions: [platform.licensing.approve_release, platform.licensing.manage]
conditions: []
routes: []
related: [licences-and-devices, subscriptions]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Licensing/DeviceView.razor
  - src/Platform/Vixly.Platform.Web/Features/Licensing/DevicePresenter.cs
  - src/Platform/Vixly.Platform.Application/UseCases/Licensing/ReleasePlatformDevice/ReleasePlatformDeviceUseCase.cs
  - src/Platform/Vixly.Platform.Application/UseCases/Licensing/DecidePlatformDeviceRelease/DecidePlatformDeviceReleaseUseCase.cs
  - src/Platform/Vixly.Platform.Application/UseCases/Licensing/RevokePlatformDevice/RevokePlatformDeviceUseCase.cs
updated: 2026-11-19
review: ok
---

Control reviews every company request to release a device's Vixly licence. There is no longer an allowance for automatic release. Check both the device's access and whether it still occupies a licence.

## Decide a release
1. Open the company’s licensing section and the device under review.
2. Verify the company, device number, reason, last use and history. Confirm that the request concerns the intended physical device.
3. Enter a meaningful **Note** recording why you accept or refuse.
4. Choose **Approve release** or **Refuse release**, then complete the requested identity confirmation.
5. Read the result and recheck the device and occupied licence count. The company receives the decision by email.

An ordinary pending release leaves the device working and its licence occupied. Approval frees that licence; refusal does not. A company can withdraw an ordinary pending request in Operations, so check its current state before deciding.

## Lost or stolen devices
When the company blocks a lost or stolen device, access stops at once but its licence remains occupied for review. Approval frees the held licence. Refusing that release keeps the licence occupied; it does not make the blocked device safe to use again.

## Revoke access
Where offered, **Revoke device** stops the selected device through the staff action. Record a note and confirm your identity. Identify a shared workstation carefully: revoking it can interrupt several people. Do not describe a company block or a pending release as a completed staff revocation.

## Example
An owner has scheduled a reduction from five licences to three. Four devices still occupy licences and one retirement request is pending. Review it before renewal; the request alone does not meet the target. If too many remain at renewal, the reduction is cancelled and the Owner is notified.
