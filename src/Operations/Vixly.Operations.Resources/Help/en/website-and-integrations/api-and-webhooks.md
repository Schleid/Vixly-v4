---
slug: api-and-webhooks
title: Review API access and webhooks
summary: The API lets connected programs read company information from your company; webhooks send selected event notices to configured addresses.
section: website-and-integrations
order: 40
permissions: [ops.settings.view]
conditions: [tenant_api]
routes: [/staff/settings/api/]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/ApiSettings/ApiSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/ApiSettings/WebhooksPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsApiSettingsEndpoints.cs
updated: 2026-11-11
review: ok
---

The API lets connected programs read company information from {brandName}; webhooks send selected event notices to configured addresses. The API is read-only.

## Steps
1. Open **API and webhooks** in the Settings part of the menu.
2. Review **API keys**, their names, state and last-used information. Treat keys as company credentials, not as customer-specific access.
3. Review **Webhooks** and compare each destination address, selected events and enabled state.
4. Check **Latest deliveries** for provider results and recent success before assuming a receiving program got an event.
5. When management controls are offered, verify the intended program or destination before making a key, adding an address or sending a test event.
6. New credentials are shown once. Store them securely through the company's normal process; never include them in screenshots, help examples or messages to customers.

## What happens next
Reading the list does not test an integration. Revocation or disabling affects that connection; a test or resend actually sends an event to the configured destination.

## Worked example
Identify the intended company program before making a key, and identify the receiving service before adding a webhook address. Give the connection a meaningful name and review its selected events. Store a newly shown credential through the company's secure process. For a delivery problem, inspect the destination's enabled state and recent result before using the offered test or resend action.

## If the next action is unavailable
A key reads company data; do not treat it as a single customer's credential. A test or resend transmits an event to the configured address. An inactive endpoint or a revoked key requires the appropriate management decision, not copying secrets into a ticket. The API reads data; it does not provide an alternative write path for changing shipments.

## On this screen
1. Address; 2. Tracking events (received, departed, arrived, ready, delivered…); 3. Add.

[![Review API access and webhooks](/help/media/operations-v2/en-api-and-webhooks.png)](/help/media/operations-v2/en-api-and-webhooks.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
