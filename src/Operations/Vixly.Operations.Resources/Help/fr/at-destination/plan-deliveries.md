---
slug: plan-deliveries
title: Planifier et solder les tournées de livraison
summary: La planification affecte les expéditions à une tournée pour votre entreprise.
section: at-destination
order: 50
permissions: [ops.delivery.plan]
conditions: []
routes: [/staff/delivery]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveriesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryRoutePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryStopPlacePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeliveryEndpoints.cs
updated: 2026-12-10
review: needs-review
---

La planification affecte les expéditions à une tournée pour {brandName}. Préparation, départ, résultats et rapprochement des espèces sont distincts.

## Étapes
1. Ouvrez la livraison, choisissez l’entrepôt et vérifiez expéditions et indications de paiement.
2. Choisissez jour et livreur, sélectionnez les expéditions puis **Planifier la tournée**. Pour le papier, suivez l’option de livreur nommé.
3. Ouvrez la tournée et vérifiez, réordonnez ou retirez les arrêts tant que proposé. **Ordonner la tournée** place les arrêts du plus proche au plus éloigné de l'entrepôt ; un arrêt absent de la carte passe en dernier tant que vous n'utilisez pas **Placer sur la carte** puis **Enregistrer l'emplacement**.
4. Utilisez **Imprimer la feuille de route** si nécessaire. Choisissez **Démarrer la tournée** au départ réel.
5. Enregistrez les résultats réels par le parcours proposé. Vérifiez tout avertissement hors ligne ou code non confirmé.
6. Au retour, vérifiez espèces et paiements de caisse requis. Utilisez **Régler** avec la somme réellement remise et expliquez tout écart.

## Ce qui se passe ensuite
Le départ place les colis en livraison et peut avertir les clients. Le rapprochement reflète retours, résultats et argent réels ; ce n’est pas un nouvel encaissement.

## Exemple concret
Choisissez entrepôt, jour et livreur puis les expéditions admissibles. Vérifiez ordre et adresses. En papier, imprimez la feuille ; sur téléphone, le livreur ouvre sa tournée. Démarrez au départ réel. Au retour, rapprochez livraisons, échecs, colis rapportés et espèces. Soldez avec le montant réellement remis après les paiements de caisse requis et expliquez les écarts.

## Si l’action suivante est indisponible
Planifier ne signifie pas partir ; partir ne signifie pas livrer. Ajouter à une tournée ne rend pas admissible un impayé bloqué. Un arrêt hors ligne peut attendre confirmation. Le rapprochement ne masque ni échec ni manque : vérifiez aussi les colis retournés.

## Sur cet écran
1. Jour; 2. Livreur Choisir un livreur Ana Pierre; 3. DEMO-0001.

[![Planifier et solder les tournées de livraison](/help/media/operations-v2/fr-plan-deliveries.png)](/help/media/operations-v2/fr-plan-deliveries.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
