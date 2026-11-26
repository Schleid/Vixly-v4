---
slug: change-a-shipment-service
title: Changer le service d’une expédition
summary: Vérifier le trajet et changer le service tant que les colis restent à l’origine.
section: at-the-counter
order: 60
permissions: [ops.shipments.manage]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShipmentEndpoints.cs
  - src/Operations/Vixly.Operations.Application/UseCases/Shipments/ChangeOperationsShipmentService/ChangeOperationsShipmentServiceUseCase.cs
updated: 2026-11-11
review: needs-review
---

La fiche permet de changer le service de transport suivant chez {brandName}. Ce changement concerne l’expédition, pas le transporteur ayant livré le carton à l’adresse de réception. Vérifiez les instructions du client et la progression réelle avant de modifier quoi que ce soit.

## Étapes
1. Retrouvez l’expédition au bureau des expéditions. Confirmez client, origine, destination et destinataire.
2. Vérifiez chaque colis et sa progression. Le contrôle est proposé uniquement tant que tous les colis restent à l’origine ; un seul carton présent ne suffit pas.
3. Lisez le service actuel et choisissez son remplacement dans **Service** si le formulaire apparaît.
4. Comparez encore ce choix aux instructions du client, puis choisissez **Changer le service**.
5. Lisez le résultat et rouvrez les détails pour confirmer le service enregistré.

## Et ensuite
Les étiquettes d’expédition déjà imprimées reviennent dans le travail d’impression après le changement. Remplacez les étiquettes concernées avant utilisation. L’action ne déplace pas les cartons et ne prouve aucun encaissement. Si le changement est refusé ou le formulaire absent, vérifiez l’étape actuelle de l’expédition et suivez la procédure d’exception de l’entreprise.

## Exemple concret
Un client demande de passer d’air standard à un autre service proposé. Ouvrez l’expédition, vérifiez origine et destination puis les choix et le montant recalculé. Confirmez le service avant enregistrement. Vérifiez ensuite service, prix et éventuel nouveau paiement ; une demande n’est terminée que lorsque le dossier la reflète.

## Si l’action suivante est indisponible
Le formulaire apparaît seulement lorsque l’état de l’expédition et des colis autorise ce changement. Ne recréez pas une expédition ouverte pour contourner l’avancement des cartons. Si le service n’est pas proposé sur le trajet, résolvez cette question plutôt que modifier un autre champ.

## Sur cet écran
1. Détails; 2. Colis; 3. Coûts et marge.

[![Changer le service d’une expédition](/help/media/operations-v2/fr-change-a-shipment-service.png)](/help/media/operations-v2/fr-change-a-shipment-service.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
