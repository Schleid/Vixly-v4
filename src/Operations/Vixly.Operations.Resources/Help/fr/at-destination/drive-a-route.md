---
slug: drive-a-route
title: Effectuer et enregistrer votre tournée
summary: Vos tournées montrent les livraisons affectées par votre entreprise.
section: at-destination
order: 60
permissions: [ops.delivery.drive]
conditions: []
routes: [/staff/drive]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DrivePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryStopForms.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/StopWayLinks.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DriveQueueText.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeliveryEndpoints.cs
updated: 2026-12-10
review: needs-review
---

Vos tournées montrent les livraisons affectées par {brandName}. Enregistrez le résultat réel de chaque arrêt, même une visite infructueuse.

## Étapes
1. Ouvrez **Mes tournées** puis votre tournée. Vérifiez arrêts et montants à collecter avant départ.
2. Utilisez **Itinéraire** pour ouvrir l'arrêt dans votre application de cartes. Sur place, comparez destinataire et étiquettes au dossier. Si l'arrêt n'était pas sur la carte, **Placer sur la carte**, puis **Utiliser ma position** devant la porte et **Enregistrer l'emplacement**.
3. Pour une livraison réussie, renseignez **Reçu par** et les code, identité, photo et signature demandés.
4. Collectez exactement les espèces affichées si requis. Si le paiement est impossible, enregistrez un échec avec le motif approprié.
5. Choisissez **Enregistrer comme livré** seulement après livraison effective, ou **Enregistrer comme non livré** avec le motif réel.
6. Si des données attendent sur le téléphone, reconnectez-vous et vérifiez leur acceptation. Examinez les codes non confirmés et rapportez colis non livrés et argent selon la procédure.

## Ce qui se passe ensuite
Une saisie hors ligne n’est confirmée qu’après acceptation. Chaque échec compte comme tentative ; la suite dépend des réglages de livraison.

## Exemple concret
À l’arrêt, comparez adresse, destinataire et identifiants avant les preuves. Indiquez le nom, recueillez sa propre signature et les photo ou code demandés, puis les espèces exactes si prévu. Si paiement ou livraison est impossible, enregistrez le bon échec avec note plutôt qu’une livraison. Reconnectez et vérifiez les saisies en attente avant de terminer.

## Si l’action suivante est indisponible
Ne signez pas pour le destinataire et ne contournez pas un code refusé en déclarant livré. Une saisie hors connexion attend envoi et acceptation. Chaque échec affecte le parcours retrait/retour. Rapportez colis non livrés et espèces réelles ; fermer le téléphone ne les règle pas.

## Sur cet écran
1. Reçu par; 2. Pièce présentée Carte d’identité Passeport Permis de conduire Autre pièce; 3. Ses 4 derniers caractères.

[![Effectuer et enregistrer votre tournée](/help/media/operations-v2/fr-drive-a-route.png)](/help/media/operations-v2/fr-drive-a-route.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
