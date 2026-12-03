---
slug: licences-and-devices
title: Approve devices and request a licence release
summary: Identify a device, approve a new request, or request release and block a lost device without confusing access with licence use.
section: team-and-company
order: 50
permissions: [ops.devices.view]
conditions: []
routes: [/staff/devices, /staff/devices/{deviceId:guid}]
related: [billing-plan-and-licences, this-device]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/DevicesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/LicenceTable.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/DeviceDetailPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeviceEndpoints.cs
updated: 2026-11-19
review: ok
---

A licence covers a device used for work at {brandName}, rather than one staff member. Identify the physical computer or phone before changing its access. A shared warehouse computer may serve several people.

## Find the device
Owners and Administrators open the company's **Billing, plan and licences** tab and its **Licences** list. Other staff with device access use their available device list. Open the device's name and check its number, kind, browser, requester and last use. The list includes occupied and free licences, new requests and devices that have ended.

## Approve a new request
For a pending device, verify the requester and intended use. If offered, choose **Approve** or **Deny** and complete the identity confirmation. Approval needs a free licence and eligible company access; creating a request does not reserve a licence.

## Retire a device
1. Open the active device you no longer need.
2. Choose **Reason**, then **Request release** and complete the identity confirmation.
3. Wait for the review decision by email. The device keeps working and its licence stays occupied while review is pending.
4. To take back a normal pending request, choose **Withdraw the request** and confirm your identity.

There is no automatic-release allowance. Requesting release does not immediately make room for a replacement computer.

## Lost or stolen
Choose **Block** for a lost or stolen active device. Access stops immediately, but its licence remains occupied until release is approved. Blocking is not a shortcut to a free licence. Review any separate country-related access warning before using an offered unblock action.

## Example
You plan to reduce five licences to three at renewal, but four devices still hold licences. Request release of the retired device early and check that approval has actually freed its licence. An unanswered request or a lost device awaiting review still counts. If too many devices remain at renewal, the scheduled reduction is cancelled and the Owner is emailed.
