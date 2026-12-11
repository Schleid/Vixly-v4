---
slug: email-catalogue
title: Review the emails Vixly sends
summary: Read the wording of every email and text message in three languages and record your review.
section: legal
order: 30
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/emails]
related: [acceptances]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Legal/EmailCatalogueView.razor
  - src/Platform/Vixly.Platform.Infrastructure/Legal/PlatformEmailCatalogue.cs
updated: 2026-12-03
review: ok
---

Open **Legal and compliance**, then **Email catalogue**. It lists every email and text message Vixly sends, from Control to companies and to TechCrafters staff, and from Operations to each company's customers and staff. Each entry says who receives it and which server sends it: Vixly's mail server, or the company's own mail server when the company has set one up.

Open an entry to read its wording in English, French and Spanish, exactly as released. Words in braces stand for details filled in when the email is sent, such as the company's name. Shared lines, such as the footer of every company email, appear as their own entry.

The wording cannot be changed here. It lives with the application and changes only with a release, so ask the development team for any change and review the email again once the release is out.

## Steps
1. Narrow the list with **Search**, the app and **Review**, then select **Apply**. Choose **Not reviewed** to see what is left, or **Changed since review** to see emails whose wording changed after your last review.
2. Open an entry and read every part in every language.
3. Write a **Review note** if you want to keep a remark, then select **Mark as reviewed**. You confirm with your second factor.

## What happens next
The review records the date, your name, your note and a fingerprint of the whole wording. When a release changes any part in any language, the fingerprint no longer matches and the entry shows **Changed since review** until it is reviewed again.

## Who sees this
The **Legal** role sees the catalogue and can record reviews. Reviewing needs the right to record compliance work; the button is hidden without it.
