---
slug: email-settings
title: Email settings
summary: Send your emails to customers from your own address, through your own mail server.
section: setting-up
order: 192
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/email]
related: [pickup-settings, delivery-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Mail/EmailSettingsPage.razor
updated: 2026-12-03
review: ok
---

Email settings let {brandName} send its emails to customers from its own address, for example notices@yourcompany.com, through its own mail server. Without them, emails leave from the default sending address. Staff sign-in emails always use the default address, so your team can still sign in if your server stops working.

## Steps
1. Open **Email**. Under **Sender**, fill in **Send from** with an address on your own domain, and if you want **Sender name** and **Replies go to**.
2. Under **Mail server**, fill in **Server**, **Port**, **User name** and **Password** from your mail host, and tick **Use a secure connection (TLS)**. Port 587 is the usual one; port 465 is not supported.
3. Choose **Save**. You confirm with a fresh code. Your emails still leave from the default address.
4. Choose **Send a test email**. The test goes to your own email. When it passes, your emails to customers leave from your address.

## What happens next
The page shows the sending records of your domain (SPF and DMARC). If they are missing, ask your domain host to add them, or your emails may land in spam. Microsoft 365 and Gmail need an app password instead of your usual password.

## If your server stops working
Your emails wait; nothing is sent from another address. Administrators get an email and a notice on every page. The waiting emails are tried again every 15 minutes and go out in order once the server works. Emails whose link or code has expired, and any email older than 7 days, are not sent and are listed under **Emails not sent**. Meanwhile customers do not get sign-up or password emails, so fix the server quickly, then choose **Send a test email**.

## Stop using your server
Choose **Stop using my server**: emails leave from the default address again, waiting ones included. Your settings are kept for later.
