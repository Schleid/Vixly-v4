---
slug: report-rules
title: Comprendre les règles du rapport de ponctualité
summary: Les paramètres définissent ce qui compte comme retard pour votre entreprise.
section: reports
order: 30
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/reports]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportRulesPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les paramètres définissent ce qui compte comme retard pour {brandName}. Ce sont des règles de mesure, pas une modification automatique des promesses d’expédition.

## Étapes
1. Ouvrez **Paramètres des rapports** dans Paramètres.
2. Lisez la tolérance de départ et comparez-la à la mesure du départ réel par rapport au départ prévu.
3. Vérifiez chaque **Service** et son objectif de jours après arrivée.
4. Un objectif vide laisse ce service non mesuré pour ce critère ; ce n’est pas un engagement à zéro jour.
5. Si la modification est proposée, réglez tolérance et objectifs selon les définitions convenues puis **Enregistrer**.
6. Relancez le rapport de ponctualité sur la période voulue et interprétez les résultats avec ces définitions.

## Ce qui se passe ensuite
Modifier une règle peut changer l’interprétation des résultats. Cela n’enregistre pas un départ, ne dédouane pas et ne libère pas un colis.

## Exemple concret
Convenez des heures de tolérance après départ prévu et des jours après arrivée pour chaque service. Saisissez ces définitions et enregistrez si proposé. Rouvrez le rapport sur la même période pour l’interpréter. Laissez un objectif vide seulement si la mesure est volontairement désactivée.

## Si l’action suivante est indisponible
Un objectif vide ne promet pas disponibilité immédiate. Une règle de rapport ne change pas l’heure de départ, la douane ou un blocage. Pour un retard étrange, examinez dates d’événements et règle avant modification.

## Sur cet écran
1. Une étape est en retard si elle part plus de ce nombre d’heures après l’heure prévue; 2. Jours après l’arrivée; 3. Enregistrer.

[![Comprendre les règles du rapport de ponctualité](/help/media/operations-v2/fr-report-rules.png)](/help/media/operations-v2/fr-report-rules.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
