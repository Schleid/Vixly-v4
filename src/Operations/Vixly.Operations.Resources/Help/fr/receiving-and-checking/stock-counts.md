---
slug: stock-counts
title: Compter les colis non déclarés sur les rayons
summary: Comparer la liste des colis non déclarés aux cartons réellement présents.
section: receiving-and-checking
order: 90
permissions: [ops.parcels.assign]
conditions: []
routes: [/staff/parcels/counts/, /staff/parcels/counts/{countId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StockCountsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StockCountPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStockCountEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Le comptage vérifie les colis non déclarés conservés par {brandName}. Il ne s’agit pas d’un inventaire des fournitures et il ne prouve pas que toutes les expéditions de l’entreprise ont été vérifiées. Contrôlez les cartons et emplacements réels plutôt que de remplir la liste de mémoire.

## Étapes
1. Ouvrez **Comptages**. Choisissez l’entrepôt et **Commencer le comptage**, ou poursuivez son comptage ouvert.
2. Lisez les identifiants et emplacements inclus. Gardez le périmètre de ce comptage à l’esprit pendant la vérification physique.
3. Scannez ou saisissez l’identifiant et choisissez **Trouvé** lorsque le carton est réellement présent. Comparez son étiquette avant d’enregistrer.
4. Recherchez un carton introuvable. Enregistrez **Manquant** avec une note utile après vérification de l’emplacement. Ne le marquez pas trouvé pour terminer la liste.
5. Relisez chaque ligne et les écarts. Choisissez **Clore le comptage** lorsque l’écran le permet et que les vérifications sont terminées.

## Et ensuite
Un comptage avec des manquants nécessite la décision indiquée sur la page. Clôturer enregistre le comptage ; cela ne retrouve pas le carton, n’attribue pas son propriétaire et ne libère pas ses blocages. Suivez l’enquête et la prochaine action prévue pour chaque écart.

## Exemple concret
Commencez le comptage de la zone des colis non déclarés d’un entrepôt. Parcourez les rayons et scannez chaque étiquette d’identification physiquement présente. Marquez trouvé seulement après avoir vu le carton. Pour un carton introuvable, indiquez manquant et une note d’enquête. Vérifiez toutes les lignes avant fermeture ; un manquant exige l’intervention du propriétaire ou d’un administrateur. Ce comptage ne concerne ni fournitures ni totalité du stock.

## Si l’action suivante est indisponible
Si le suivi transporteur n’est pas reconnu, utilisez l’étiquette d’identification de l’entrepôt. Ne marquez pas trouvé un carton absent pour équilibrer les totaux. Un carton retrouvé après signalement demande vérification du dossier ; fermer un comptage ne prouve pas que l’écart physique est résolu.

## Sur cet écran
1. Scannez ou saisissez l’identifiant du colis; 2. Trouvé; 3. Clore le comptage.

[![Compter les colis non déclarés sur les rayons](/help/media/operations-v2/fr-stock-counts.png)](/help/media/operations-v2/fr-stock-counts.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
