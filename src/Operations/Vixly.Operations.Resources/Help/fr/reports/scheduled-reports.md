---
slug: scheduled-reports
title: Programmer l’envoi d’un rapport par courriel
summary: Une programmation envoie des exports récurrents au personnel choisi chez votre entreprise.
section: reports
order: 20
permissions: [ops.reports.operations, ops.reports.finance]
conditions: []
routes: []
related: [reports]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportScheduleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportSchedulesPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Une programmation envoie des exports récurrents au personnel choisi chez {brandName}. Vérifiez destinataires et filtres avant envois répétés.

## Étapes
1. Exécutez le rapport et définissez les filtres des futurs exports.
2. Dépliez **Envoyer ce rapport régulièrement** sur sa page.
3. Choisissez **Fréquence** et **Fichier**. La période correspond au jour, à la semaine ou au mois écoulé, pas à des dates historiques figées.
4. Dans **Envoyer à**, sélectionnez les bonnes personnes. Vérifiez chaque destinataire.
5. Choisissez **Programmer** et examinez la programmation dans la liste.
6. Vérifiez prochaine exécution et dernier envoi. Utilisez **Arrêter** lorsque l’envoi n’est plus voulu.

## Ce qui se passe ensuite
Chaque destinataire reçoit seulement ce que son accès actuel permet. Enregistrer la programmation ne prouve pas la livraison du premier courriel.

## Exemple concret
Après exécution du bon rapport et des filtres, ouvrez la programmation. Choisissez fréquence, fichier et personnes précises. Enregistrez puis vérifiez prochaine exécution et dernier envoi. La période suit le jour, la semaine ou le mois terminé ; les anciennes dates ne restent pas figées.

## Si l’action suivante est indisponible
Chaque destinataire reçoit selon son accès actuel. N’ajoutez pas quelqu’un sans rapport pour contourner une restriction. Vérifiez une programmation existante avant doublon. Arrêtez l’ancienne avec son action : une seconde copie ne la remplace pas.

## Sur cet écran
1. Fréquence Chaque matin (la veille) Chaque lundi (la semaine passée) Le 1er (le mois dernier); 2. Fichier CSV Excel; 3. Ana Pierre.

[![Programmer l’envoi d’un rapport par courriel](/help/media/operations-v2/fr-scheduled-reports.png)](/help/media/operations-v2/fr-scheduled-reports.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
