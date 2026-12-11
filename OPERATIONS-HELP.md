# Operations help — start here

2026-11-19 licensing update: the plan/device text is revised for the new workflow. Its new screenshots are still pending because the sandbox browser connection is unavailable. This focused update has not passed final illustration coverage checks. See [licensing update and remaining work](docs/help/HELP-LICENSING-2026-11-19.md). The completeness statement below describes the earlier 2026-11-11 illustration set.

The Operations wiki belongs to the staff application, separate from Customer help. All 100 topics have localized, numbered browser-page illustrations. Receiving and counter drop-off also show a second action screen.

The 2026-11-11 revision replaces repeated generic paragraphs with task-specific examples and recovery instructions across 99 guides, retaining the existing detailed claims guide. Illustrations use the actual application components with fictional data; they do not certify completed live transactions.

## Open the complete local review copy

- [English — all Operations topics](docs/help/operations-preview/en/index.html)
- [Français — tous les sujets](docs/help/operations-preview/fr/index.html)
- [Español — todos los temas](docs/help/operations-preview/es/index.html)

Open one of these HTML files in your browser. The review copy uses a fictional company and shows every topic. Illustrations use local files in this V4 checkout. Keep the checkout folders together. Application forms are not available in this review copy.

## Open help inside Operations

Build and run the updated `src/Operations/Vixly.Operations.Web` application using your normal V4 configuration. Sign in as staff, then choose **Help** in the staff menu or open `/staff/help`. The header's help link opens the article for the current page. Articles are filtered by the person's work and the company's plan features.

These changes are saved in this V4 folder. Updating the remote demo requires its normal deployment process; this work does not deploy it.

## Source and checks

- Articles: `src/Operations/Vixly.Operations.Resources/Help/{en,fr,es}/`
- Illustrations: `src/Operations/Vixly.Operations.Web/wwwroot/help/media/operations-v2/`
- Build plan: [Operations scope](docs/help/HELP-4-OPERATIONS.md)
- Verification: [completion record](docs/help/HELP-4-COMPLETION.md)

French and Spanish drafts still require native-language review. Owner acceptance and any live workflow checks are recorded separately from local implementation and automated validation.
