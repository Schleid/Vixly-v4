---
slug: incoming-packages
title: Vérifier les colis en route
summary: Comparer les annonces clients aux colis reçus et aux dates attendues.
section: receiving-and-checking
order: 80
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels/incoming]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/IncomingPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsIncomingEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La liste des colis attendus aide {brandName} à suivre les annonces avant réception. Une date prévue sert au suivi ; elle ne prouve pas une livraison du transporteur. Vérifiez la fiche et les preuves disponibles avant de dire au client que ses marchandises sont arrivées à l’entrepôt.

## Étapes
1. Ouvrez **À recevoir** dans les vues des colis. Choisissez la vue adaptée : colis attendus, en retard ou autre vue proposée.
2. Saisissez un suivi ou un code client dans la recherche. Précisez transporteur, entrepôt et dates pour réduire les résultats, puis choisissez **Rechercher**.
3. Comparez suivi, contenu, date attendue et entrepôt. Ne remplacez pas le suivi du transporteur par un numéro de commande de boutique.
4. Lisez l’état de réception et l’affectation à une expédition. Ouvrez le lien du colis s’il existe pour consulter la réception réelle.
5. Utilisez **Exporter (CSV)** uniquement si vous avez besoin d’une copie de travail de la liste filtrée. Gardez ce fichier privé.

## Et ensuite
Suivez les annonces en retard selon la procédure des colis manquants. Un retard ne prouve pas une perte. Si une commande a plusieurs suivis, vérifiez chaque annonce séparément plutôt que de considérer toute la commande comme un carton reçu.

## Exemple concret
Un client annonce un colis prévu demain. Vérifiez transporteur, suivi, client et date attendue dans les arrivages. L’annonce décrit une attente ; elle ne prouve pas la présence du carton à l’entrepôt. À l’arrivée physique, la réception scanne l’étiquette transporteur et rattache le colis dans son dossier réel.

## Si l’action suivante est indisponible
Une date prévue dépassée ne prouve pas une perte dans l’entrepôt. Vérifiez d’abord la livraison du transporteur et le lieu, puis les colis reçus et non identifiés. Pour une annonce répétée du même suivi, examinez l’existante avant une nouvelle création opérationnelle.

## Sur cet écran
1. Transporteur; 2. Entrepôt; 3. Prévu du.

[![Vérifier les colis en route](/help/media/operations-v2/fr-incoming-packages.png)](/help/media/operations-v2/fr-incoming-packages.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
