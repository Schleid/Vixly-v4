# Operations H4d: Dispatch and destination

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
| bundles | Build and close a bundle | ops.bundles.manage |  | present / draft / draft |
| fill-a-bundle | Scan packages into a bundle | ops.bundles.fill |  | present / draft / draft |
| repack-boxes | Prepare a repack box | ops.bundles.manage, ops.bundles.fill |  | present / draft / draft |
| dispatches | Prepare and dispatch bundles | ops.dispatches.manage |  | present / draft / draft |
| dispatch-documents | Prepare dispatch documents | ops.dispatches.manage |  | present / draft / draft |
| events | Read and record shipment events | ops.events.view, ops.events.add |  | present / draft / draft |
| receive-an-arrival | Receive an arrival at your warehouse | ops.arrivals.receive |  | present / draft / draft |
| customs | Record a customs update | ops.customs.record |  | present / draft / draft |
| arrival-discrepancies | Investigate missing and extra arrival cargo | ops.arrivals.receive |  | present / draft / draft |
| pickup-counter | Release packages at the pickup counter | ops.pickup.release |  | present / draft / draft |
| plan-deliveries | Plan and settle home-delivery routes | ops.delivery.plan |  | present / draft / draft |
| drive-a-route | Drive and record your delivery route | ops.delivery.drive |  | present / draft / draft |
| partner-agents-at-a-glance | Work as a destination partner agent | ops.arrivals.receive, ops.customs.record, ops.pickup.release, ops.delivery.plan, ops.delivery.drive | partner_agents | present / draft / draft |

## Verification and limits

- English instructions were written against the listed components, endpoint mappings and use-case/source checks. Labels resolve from each language’s actual resources.
- Every article has a localized browser-document illustration, numbered markers, alternative text and a full-size image link. The corrected capture set marks the corresponding populated action controls; list and overview topics illustrate their entry controls.
- The loopback fixture uses actual components and fictional presentation records. It has no database, real identity, provider credentials or business POST handlers. No live financial, legal, staff-access or delivery-proof actions were performed for these chapters.
- Automated publication, route, branding, image/hash, reader-hiding and browser-rendering checks are recorded in the completion record. They do not certify business transaction completion.
- Native French/Spanish review and the full role-specific development-demo walkthrough remain release/acceptance work. Existing H4b authorized training evidence is preserved separately.

Final correction, 2026-11-11: replaced repeated generic copy with task-specific examples and failure handling; regenerated localized action illustrations. Final checks and remaining owner/native-language acceptance are in [the completion record](HELP-4-COMPLETION.md).
