---
slug: parcels
title: Retrouver un colis
summary: Rechercher les colis reçus et vérifier leur fiche avant toute action.
section: receiving-and-checking
order: 70
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels, /staff/parcels/{parcelId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsParcelEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La liste des colis permet de retrouver un colis reçu par {brandName}. Le suivi du transporteur identifie sa livraison entrante ; l’identifiant du colis identifie la fiche d’entrepôt. Vérifiez les deux avant d’agir ou de répondre au client. Deux cartons du même client restent deux fiches distinctes.

## Étapes
1. Ouvrez **Colis**. Choisissez la vue adaptée, par exemple tous les colis ou les colis non identifiés.
2. Saisissez l’identifiant, le suivi ou les renseignements client acceptés par la recherche, puis choisissez **Rechercher**. Précisez l’entrepôt si ce choix est proposé.
3. Ouvrez l’identifiant du colis. Comparez suivi, code client, entrepôt et emplacement avec l’étiquette physique.
4. Lisez la progression et toutes les raisons de blocage. Consultez l’état, les mesures et les photos disponibles. Plusieurs blocages peuvent concerner le même colis.
5. Utilisez uniquement les actions proposées pour le bon colis. Rechercher ou ouvrir une fiche ne reçoit, ne libère, ne déplace ni n’expédie le carton.

## Et ensuite
Sans résultat, vérifiez l’orthographe et l’entrepôt avant de changer de liste. Une annonce peut encore figurer parmi les colis attendus. Ne créez pas une autre réception uniquement pour obtenir un résultat de recherche.

## Exemple concret
Un client fournit un suivi transporteur. Recherchez-le, ouvrez l’identifiant correspondant et vérifiez client, entrepôt, état et position physique. Lisez l’historique pour distinguer réception, contrôle, blocage et déplacement. Utilisez rayon ou lot actuel pour trouver le carton. Ouvrez l’expédition pour une question de destinataire, service ou ensemble de colis.

## Si l’action suivante est indisponible
Un numéro ressemblant n’est pas une correspondance. Effacez les filtres ou vérifiez les vues arrivages et non identifiés avant de conclure à une absence. Suivi transporteur, identifiant entrepôt, numéro d’expédition et suivi client désignent des choses différentes ; transmettez le numéro exact pour enquête.

## Sur cet écran
1. Code client; 2. Le numéro de suivi du transporteur; 3. Emplacement.

[![Retrouver un colis](/help/media/operations-v2/fr-parcels.png)](/help/media/operations-v2/fr-parcels.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
