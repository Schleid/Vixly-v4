# Vixly.Operations.Web

Staff / warehouse application (Blazor Server). One cookie scheme: staff. No customer routes.

| | |
|---|---|
| Owner | Operations team |
| Build stage | 2 |
| May reference | Application, Infrastructure (composition root only), its Resources, Shared.UI, Shared.Help, Shared.Hosting and Shared.Localization (Global Standard section 3) |
| Must not reference | Customer plane; policy-scheme routers; business logic in components. |

Governed by the [Global Standard](../../../docs/global/VIXLY-GLOBAL-STANDARD.md). Do not add code here until this project's stage opens.

Operations help starts at `/staff/help` under the existing staff/device/access gates. Articles belong to Resources; the request-owned reader reuses GetOperationsMenu and known plan features. All planned chapters are implemented locally, with 100 guides per language and 168 fictional task-area images across 56 topics. Start at the V4 root's `OPERATIONS-HELP.md` for a portable HTML review copy. See `docs/help/HELP-4-COMPLETION.md` for checks and acceptance limits. Owner sign-off, native-language review and deployment remain separate.
