---
slug: missing-package-reports
title: Examiner un signalement de colis manquant
summary: Lire les preuves, examiner les colis similaires et utiliser les réponses proposées.
section: receiving-and-checking
order: 100
permissions: [ops.parcels.view]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketPage.razor
  - src/Operations/Vixly.Operations.Application/Tickets/OperationsTicketDepartments.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsTicketEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un signalement demande à {brandName} de rechercher une livraison que le client ne retrouve pas. Lisez le dossier avant de conclure qu’un carton lui appartient. Des chiffres de suivi proches donnent une piste à examiner ; ils ne prouvent pas la propriété.

## Étapes
1. Ouvrez les tickets et choisissez le sujet colis ainsi que les filtres d’état ou d’entrepôt adaptés. Ouvrez le bon dossier.
2. Comparez suivi, transporteur, message et preuve de livraison. Vérifiez adresse et dates déclarées avec les fiches réelles de l’entrepôt.
3. Examinez les colis similaires proposés. Ouvrez le colis concerné et comparez étiquette, expéditeur et photos disponibles. Une fin de suivi identique ne suffit pas.
4. Si les contrôles de liaison sont proposés, indiquez la vérification réellement fournie avant de relier le bon colis.
5. Si une réponse est proposée, expliquez clairement les preuves et la prochaine étape, puis choisissez **Envoyer**. Sélectionnez **Résoudre le ticket** uniquement lorsque le problème est résolu.

## Et ensuite
Vérifiez conversation enregistrée et état du ticket. Consulter ne répond pas et ne clôture pas le dossier. Distinguez une enquête transporteur encore ouverte d’un carton réellement retrouvé et vérifié. Gardez preuves et messages dans le traitement du dossier par l’entreprise.

## Exemple concret
Pour un signalement livré hier selon le transporteur, comparez suivi, date, adresse et justificatifs. Recherchez les colis non identifiés possibles et leurs étiquettes et expéditeurs réels. Lisez la conversation avant de redemander une information fournie. Répondez ou liez un colis seulement après avoir établi qu’il s’agit de ce client et de ce carton.

## Si l’action suivante est indisponible
Un colis ressemblant est une piste, pas une preuve de propriété. N’attribuez pas le colis d’un autre pour clore le ticket. Expliquez les vérifications et preuves manquantes. Répondre ne réceptionne pas de colis, ne règle pas un sinistre et ne supprime pas les autres blocages.

## Sur cet écran
1. Message; 2. Résoudre le ticket; 3. Envoyer.

[![Examiner un signalement de colis manquant](/help/media/operations-v2/fr-missing-package-reports.png)](/help/media/operations-v2/fr-missing-package-reports.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
