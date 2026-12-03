---
slug: holds
title: Examiner les blocages et réponses clients
summary: Comprendre un blocage et enregistrer la décision suivante proposée.
section: receiving-and-checking
order: 60
permissions: [ops.holds.manage]
conditions: []
routes: [/staff/holds]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Inspection/HoldsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/HoldAnswersCell.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionWorkEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les blocages expliquent pourquoi un colis ne peut pas poursuivre le traitement normal de {brandName}. Plusieurs raisons peuvent concerner le même colis. Lisez le motif et l’action attendue avant de considérer qu’une réponse ou un paiement résout toute la situation.

## Étapes
1. Ouvrez **Retenues**. Choisissez le motif à traiter et vérifiez le périmètre d’entrepôt affiché.
2. Ouvrez la fiche si nécessaire et comparez colis physique et client avant toute action. Lisez tous les motifs.
3. Examinez la réponse client et les documents proposés. Acceptez ou refusez la réponse concernée avec les contrôles disponibles et une explication claire.
4. Utilisez **Lever** uniquement pour un motif réellement résolu. Sélectionnez ce blocage et ajoutez une note utile ; libérer un motif ne résout pas les autres.
5. Pour une marchandise non réclamée ou une destruction proposée, consultez la décision séparée et la politique de l’entreprise. L’approbation ne remplace pas une simple libération de blocage.

## Et ensuite
Vérifiez le résultat et les blocages restants. N’effectuez aucune destruction ou remise uniquement parce que vous avez ouvert un panneau d’approbation. Suivez le processus approuvé et gardez des notes expliquant les faits. Si l’action nécessaire est absente, recherchez la condition restante plutôt que de choisir un autre motif au hasard.

## Exemple concret
Ouvrez le colis bloqué et lisez tous ses motifs. Pour une question client, examinez question, réponse, pièces jointes et déclaration ensemble. Vérifiez que la réponse satisfait l’exigence avant la libération proposée. Un refus d’inspection nécessitant approbation d’élimination reste dans la zone contrôlée pendant la décision distincte.

## Si l’action suivante est indisponible
Résoudre une question ne supprime pas tous les blocages. Douane, identification et conformité restent distinctes. Libération et élimination ne servent pas à raccourcir la liste. Si l’action attendue manque, lisez l’état et l’étape requise plutôt que recevoir le colis à nouveau.

## Sur cet écran
1. Retenues; 2. En souffrance depuis 0 jours.

[![Examiner les blocages et réponses clients](/help/media/operations-v2/fr-holds.png)](/help/media/operations-v2/fr-holds.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
