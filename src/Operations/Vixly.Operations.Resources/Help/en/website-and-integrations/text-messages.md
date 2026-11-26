---
slug: text-messages
title: Review SMS and WhatsApp notices
summary: Text notices use the messaging account connected for your company.
section: website-and-integrations
order: 30
permissions: [ops.settings.view]
conditions: [text_messages]
routes: [/staff/settings/messages/]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Texts/TextSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsTextEndpoints.cs
updated: 2026-11-11
review: ok
---

Text notices use the messaging account connected for {brandName}. Customers choose an available channel and give consent through their portal.

## Steps
1. Open the messages page in the Settings part of the menu.
2. Review whether a provider account is connected and which SMS and WhatsApp senders are configured.
3. Review the notice list to see which business events are selected for text delivery.
4. For WhatsApp, compare the configured approved template for each notice. A selected event without the required provider setup does not establish delivery.
5. Review recent messages, their channel and provider result when shown. Use the displayed masked destination to investigate the intended case.
6. If editing controls are available, keep account credentials private and verify the intended sender and templates before saving changes. Do not paste provider secrets into tickets or screenshots.

## What happens next
A message recorded as attempted is not necessarily delivered. Customer consent, selected channel, company settings and provider results determine the actual outcome.

## Worked example
Review the connected messaging provider, SMS sender and WhatsApp sender. Match each enabled notice with its intended event and, for WhatsApp, the approved template configured for that event. When investigating a missed notice, inspect recent message results together with the customer's chosen channel and consent, rather than assuming every customer receives every channel.

## If the next action is unavailable
An attempted message can fail at the provider. A customer without the required consent or channel selection is different from a failed delivery. Connecting an account, enabling an event and supplying a template are separate setup steps. Keep provider credentials out of support replies, screenshots and customer records.

## On this screen
1. SMS from (number or MG…); 2. WhatsApp from (number); 3. Save the account.

[![Review SMS and WhatsApp notices](/help/media/operations-v2/en-text-messages.png)](/help/media/operations-v2/en-text-messages.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
