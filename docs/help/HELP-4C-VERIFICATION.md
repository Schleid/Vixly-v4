# Operations H4c: Money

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
| take-a-payment | Take a payment at the cashier | ops.payments.take |  | present / draft / draft |
| cash-drawers | Open and close your cash drawer | ops.payments.take |  | present / draft / draft |
| confirm-zelle-and-transfers | Confirm Zelle and bank transfers | ops.payments.confirm |  | present / draft / draft |
| refunds | Refund a payment | ops.payments.refund |  | present / draft / draft |
| invoices | Find and read an invoice | ops.invoices.view |  | present / draft / draft |
| credit-notes-and-voids | Request or decide a credit note or void | ops.credits.request, ops.credits.approve |  | present / draft / draft |
| credit-accounts | Manage customer credit accounts | ops.customers.credit |  | present / draft / draft |
| supplies-stock | Receive, move and count supplies stock | ops.supplies.stock |  | present / draft / draft |
| supply-discounts | Approve a supplies discount | ops.discounts.approve |  | present / draft / draft |
| bills-and-vendors | Read and process bills from vendors | ops.bills.enter, ops.bills.approve, ops.costs.view |  | present / draft / draft |
| profit | Review profit per shipment | ops.costs.view |  | present / draft / draft |

## Verification and limits

- English instructions were written against the listed components, endpoint mappings and use-case/source checks. Labels resolve from each language’s actual resources.
- Every article has a localized browser-document illustration, numbered markers, alternative text and a full-size image link. The corrected capture set marks the corresponding populated action controls; list and overview topics illustrate their entry controls.
- The loopback fixture uses actual components and fictional presentation records. It has no database, real identity, provider credentials or business POST handlers. No live financial, legal, staff-access or delivery-proof actions were performed for these chapters.
- Automated publication, route, branding, image/hash, reader-hiding and browser-rendering checks are recorded in the completion record. They do not certify business transaction completion.
- Native French/Spanish review and the full role-specific development-demo walkthrough remain release/acceptance work. Existing H4b authorized training evidence is preserved separately.

Final correction, 2026-11-11: replaced repeated generic copy with task-specific examples and failure handling; regenerated localized action illustrations. Final checks and remaining owner/native-language acceptance are in [the completion record](HELP-4-COMPLETION.md).
