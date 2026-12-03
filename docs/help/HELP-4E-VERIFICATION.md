# Operations H4e: Team, company, integrations and reports

| | |
|---|---|
| Date | 2026-11-11 |
| Implementation | Built locally in the V4 checkout |
| Owner sign-off | Pending |
| Deployment | None |

The owner's instruction to complete Operations and place it in the V4 folder authorizes implementation of the remaining chapters together. It does not imply owner sign-off or native translation approval. See [completion checks](HELP-4-COMPLETION.md).

## Articles

| Slug | English title | Reader permissions (any) | Conditions | en / fr / es |
|---|---|---|---|---|
| invite-staff | Invite a staff member | ops.staff.invite |  | present / draft / draft |
| invite-a-partner-agent | Invite a destination partner agent | ops.staff.invite | partner_agents | present / draft / draft |
| manage-a-staff-account | Manage a staff account's status | ops.staff.lock, ops.staff.suspend, ops.staff.reactivate, ops.staff.deactivate, ops.staff.reset_second_factor, ops.staff.end_sessions |  | present / draft / draft |
| roles-and-warehouses | Understand roles and warehouse scope | ops.roles.view |  | present / draft / draft |
| licences-and-devices | Review licences and approved devices | ops.devices.view |  | present / draft / draft |
| company-profile | Review your company's details | ops.company.view |  | present / draft / draft |
| subscription-invoices | Read your subscription invoices | ops.company.view |  | present / draft / draft |
| terms | Read and accept the company's service terms | ops.company.view |  | present / draft / draft |
| audit-and-activity | Review history and sign-in activity | ops.audit.view |  | present / draft / draft |
| website-look-and-content | Change the website's look and content | ops.brand.edit, ops.brand.publish | website_theme | present / draft / draft |
| text-messages | Review SMS and WhatsApp notices | ops.settings.view | text_messages | present / draft / draft |
| api-and-webhooks | Review API access and webhooks | ops.settings.view | tenant_api | present / draft / draft |
| reports | Run and export a report | ops.reports.operations, ops.reports.finance |  | present / draft / draft |
| scheduled-reports | Schedule a report by email | ops.reports.operations, ops.reports.finance |  | present / draft / draft |
| report-rules | Understand the on-time report rules | ops.settings.view |  | present / draft / draft |

The existing `setting-up/company-website` article supplies the planned company-website topic and now has localized illustrations. It was preserved rather than duplicated.

## Verification and limits

- English instructions were written against the listed components, endpoint mappings and use-case/source checks. Labels resolve from each language’s actual resources.
- Every article has a localized browser-document illustration, numbered markers, alternative text and a full-size image link. The corrected capture set marks the corresponding populated action controls; list and overview topics illustrate their entry controls.
- The loopback fixture uses actual components and fictional presentation records. It has no database, real identity, provider credentials or business POST handlers. No live financial, legal, staff-access or delivery-proof actions were performed for these chapters.
- Automated publication, route, branding, image/hash, reader-hiding and browser-rendering checks are recorded in the completion record. They do not certify business transaction completion.
- Native French/Spanish review and the full role-specific development-demo walkthrough remain release/acceptance work. Existing H4b authorized training evidence is preserved separately.

Final correction, 2026-11-11: replaced repeated generic copy with task-specific examples and failure handling; regenerated localized action illustrations. Final checks and remaining owner/native-language acceptance are in [the completion record](HELP-4-COMPLETION.md).
