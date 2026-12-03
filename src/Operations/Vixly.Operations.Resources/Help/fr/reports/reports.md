---
slug: reports
title: Exécuter et exporter un rapport
summary: Les rapports résument l’activité et les résultats de votre entreprise.
section: reports
order: 10
permissions: [ops.reports.operations, ops.reports.finance]
conditions: []
routes: [/staff/reports, /staff/reports/{key}]
related: [scheduled-reports, report-rules, profit]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les rapports résument l’activité et les résultats de {brandName}. Rapports et colonnes financières disponibles dépendent du travail visible pour vous.

## Étapes
1. Ouvrez **Rapports** et choisissez le rapport adapté.
2. Lisez sa description avant de comparer des chiffres de rapports différents.
3. Choisissez dates, regroupement, dimension, entrepôt ou nombre de jours proposés pour ce rapport.
4. Choisissez **Afficher** et vérifiez filtres, lignes, totaux et comparaison précédente éventuelle.
5. Lisez tout avis de résultat tronqué avant de considérer les lignes comme liste complète.
6. Utilisez l’export CSV, tableur ou PDF proposé. Vérifiez ses filtres avant transmission par la procédure d’entreprise.

## Ce qui se passe ensuite
Les rapports lisent les dossiers sans les corriger. Examinez un chiffre inattendu dans son parcours source et distinguez volumes opérationnels et montants financiers.

## Exemple concret
Pour comparer MIA et PAP sur un mois, choisissez un rapport opérationnel, la période et le regroupement entrepôt proposé. Appliquez, lisez colonnes et totaux puis exportez le même résultat. Pour un nombre précis, revenez aux dossiers. Les colonnes et rapports financiers peuvent différer selon le lecteur.

## Si l’action suivante est indisponible
Graphique, total groupé et détail exporté peuvent résumer différemment. Lisez les avis de troncature. Comparez dates et regroupements identiques ; une colonne financière absente ne signifie pas revenu nul. Un rapport ne corrige pas les sources.

## Sur cet écran
1. Du; 2. Au; 3. Lignes Période Entrepôt.

[![Exécuter et exporter un rapport](/help/media/operations-v2/fr-reports.png)](/help/media/operations-v2/fr-reports.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
