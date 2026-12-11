---
slug: dispatches
title: Préparer et expédier des lots
summary: Un départ regroupe les lots fermés voyageant ensemble pour votre entreprise.
section: consolidation-and-dispatch
order: 40
permissions: [ops.dispatches.manage]
conditions: []
routes: [/staff/dispatches, /staff/dispatches/{dispatchId:guid}]
related: [dispatch-documents, bundles, receive-an-arrival]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchLegsPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDispatchEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un départ regroupe les lots fermés voyageant ensemble pour {brandName}. Planification, manifeste et déplacement réel sont des étapes distinctes.

## Étapes
1. Ouvrez les départs et créez le trajet avec origine, destination, service et heure limite.
2. Ouvrez le départ et ajoutez des lots compatibles avec **Scannez ou saisissez un numéro de colis groupé** et **Ajouter** ou les candidats proposés.
3. Vérifiez les lots. Ajoutez les étapes de transport avec transporteur, lieux, références et horaires dans le fuseau affiché.
4. Avant **Clôturer et manifester**, vérifiez au moins un lot, une étape et les documents.
5. Enregistrez départs et arrivées réels de chaque étape avec les commandes proposées au moment du mouvement.
6. Si l’annulation est proposée avant départ, utilisez **Annuler l’expédition** avec le motif réel ; vérifiez la disponibilité des lots avant une nouvelle planification.

## Ce qui se passe ensuite
Le manifeste verrouille la liste des lots. Il ne signifie ni départ du véhicule ni réception à destination.

## Exemple concret
Planifiez de MIA vers la bonne destination PAP pour un service. Ajoutez les lots fermés compatibles puis les étapes réelles avec transporteur, lieux, référence et horaires. Fermez et établissez le manifeste après vérification. Au départ réel du premier véhicule, indiquez l’heure réelle. Les autres étapes restent distinctes du scan de réception à destination.

## Si l’action suivante est indisponible
Il faut au moins un lot et une étape avant fermeture. Un lot manifesté ne se modifie pas comme un emballage encore libre. Utilisez le fuseau affiché. Annuler avant départ libère les lots ; cela diffère d’un échec de livraison après transport.

## Sur cet écran
1. Transporteur Aucun transporteur (camion propre); 2. Mode Aérien Maritime Routier; 3. Départ.

[![Préparer et expédier des lots](/help/media/operations-v2/fr-dispatches.png)](/help/media/operations-v2/fr-dispatches.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
