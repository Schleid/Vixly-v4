---
slug: shipments-desk
title: Utiliser le bureau des expéditions
summary: Retrouver une expédition, vérifier ses colis et ouvrir ses documents.
section: at-the-counter
order: 50
permissions: [ops.shipments.view]
conditions: []
routes: [/staff/shipments/, /staff/shipments/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShipmentEndpoints.cs
updated: 2026-11-20
review: needs-review
---

Le bureau présente les trajets suivants pris en charge par {brandName}. Une expédition regroupe instructions et colis ; le suivi du transporteur d’un carton entrant est un autre identifiant. Vérifiez client, trajet et destinataire avant de répondre à une question sur l’expédition.

## Étapes
1. Ouvrez **Envois**. Choisissez la vue adaptée et précisez entrepôt, service ou pays si nécessaire.
2. Saisissez numéro d’expédition, code client ou destinataire dans la recherche, puis choisissez **Afficher**.
3. Ouvrez l’expédition concernée. Comparez origine, destination, destinataire, service et état. Lisez les messages indiquant que des marchandises attendent encore les instructions du client.
4. Consultez les colis reçus et attendus. Vérifiez blocages, mesures et étiquettes sans supposer que toutes les annonces sont arrivées.
5. Ouvrez **Liste de colisage (PDF)** ou **Facture commerciale pro forma (PDF)** si proposés et nécessaires. Ces documents ne prouvent pas un paiement.
6. Utilisez **Exporter (CSV)** pour une copie de travail de la liste filtrée, à garder privée.

## Et ensuite
Consulter une expédition ne change pas son service, ne règle pas sa facture et n’expédie pas ses cartons. Utilisez l’action précise et vérifiez le résultat. Sans résultat, vérifiez vue et filtres avant de créer autre chose ou de conclure à une perte.

## Exemple concret
Retrouvez l’expédition par son numéro ou les données client et destinataire. Comparez service, origine, destination finale, nombre de colis et état avant documents. Ouvrez les colis individuels si un carton manque ou reste bloqué : l’expédition regroupe plusieurs parcours. Exportez après application des filtres voulus.

## Si l’action suivante est indisponible
Numéro d’expédition, suivi client et suivi transporteur d’un colis sont différents. Une expédition ouverte peut manquer de montant final ou de suivi. La réservation ne prouve ni départ ni remise de tous les colis. Une expédition indique **Terminé** dès que tous ses colis sont livrés ou retirés, ce qui n’arrive qu’une fois payée ou portée au compte ; elle quitte alors **À envoyer** pour **Terminés**. Utilisez les historiques individuels pour établir les faits.

## Sur cet écran
1. Afficher; 2. Entrepôt; 3. Service.

[![Utiliser le bureau des expéditions](/help/media/operations-v2/fr-shipments-desk.png)](/help/media/operations-v2/fr-shipments-desk.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
