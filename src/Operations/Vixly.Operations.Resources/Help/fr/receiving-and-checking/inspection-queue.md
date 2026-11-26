---
slug: inspection-queue
title: Traiter la file des inspections de conformité
summary: Ouvrir un colis sélectionné, commencer l’inspection et enregistrer les constatations.
section: receiving-and-checking
order: 50
permissions: [ops.inspection.perform]
conditions: []
routes: [/staff/inspection/queue, /staff/inspection/queue/{inspectionId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionQueuePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionWorkPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionOutcomeForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionWorkEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La file contient les colis sélectionnés pour un contrôle supplémentaire chez {brandName}. Elle est distincte du poste enregistrant poids, dimensions et état. Lisez le motif de sélection et les restrictions de la destination avant d’ouvrir le carton.

## Étapes
1. Ouvrez **File d'inspection**. Recherchez l’identifiant ou filtrez l’entrepôt, puis ouvrez le colis.
2. Comparez son identité et sa déclaration. Consultez **Ce que dit la liste pour cette destination** pour la destination affichée.
3. Lorsque vous commencez réellement à ouvrir et contrôler le carton, choisissez **Commencer l'inspection**. Ne commencez pas d’autres inspections uniquement pour vider la liste d’attente.
4. Enregistrez les articles réellement trouvés, le résultat, les notes et les photos du contenu. Distinguez vos constatations de la déclaration du client.
5. Pour un blocage nécessitant une réponse client, expliquez **Ce que le client doit faire** avec des mots compréhensibles. Complétez les frais et informations de contact concernés.
6. Choisissez **Enregistrer le résultat** après vérification.

## Et ensuite
Lisez le résultat enregistré et les blocages restants. Avant une destruction, enregistrez l’appel au client et suivez la politique de l’entreprise ; l’approbation indiquée reste nécessaire. Enregistrer le résultat n’autorise pas une destruction immédiate du colis.

## Exemple concret
Une batterie déclarée déclenche un contrôle de conformité. Ouvrez l’entrée et comparez identifiant, déclaration et restrictions à destination avec le carton. Démarrez au moment de l’ouverture. Dans le résultat, indiquez constatations, preuves et décision appropriée, y compris l’exigence à satisfaire pour un article restreint. Lisez l’état enregistré avant de remettre le carton au rangement normal.

## Si l’action suivante est indisponible
Le contrôle des mesures ne remplace pas cette décision. Un article absent de la liste suggérée n’est pas automatiquement acceptable : suivez les règles applicables de l’entreprise et du transporteur. Un refus en attente d’élimination reste bloqué jusqu’à la décision distincte requise. Ne choisissez pas un résultat acceptable uniquement pour vider la file.

## Sur cet écran
1. Accepté; 2. Remarques; 3. Le client doit Documents requis Permis requis Valeur à confirmer Frais à payer.

[![Traiter la file des inspections de conformité](/help/media/operations-v2/fr-inspection-queue.png)](/help/media/operations-v2/fr-inspection-queue.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
