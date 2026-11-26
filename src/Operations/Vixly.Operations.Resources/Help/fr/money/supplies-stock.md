---
slug: supplies-stock
title: Recevoir, déplacer et compter les fournitures
summary: Le stock suit les matériaux d’emballage de votre entreprise.
section: money
order: 80
permissions: [ops.supplies.stock]
conditions: []
routes: [/staff/supplies/stock]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyStockPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyStockForms.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsSupplyStockEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Le stock suit les matériaux d’emballage de {brandName}. Il est distinct des colis clients et des comptages de colis non déclarés.

## Étapes
1. Ouvrez **Stock de fournitures** et choisissez l’entrepôt.
2. Pour une réception, utilisez **Réceptionner des fournitures**, choisissez **Fourniture**, saisissez quantité réelle et référence puis **Ajouter au stock**.
3. Pour corriger, utilisez **Ajuster le stock**, renseignez **En plus ou en moins** positif ou négatif, motif et note, puis **Ajuster**.
4. Pour un transfert, indiquez destination et quantité sous **Envoyer à un autre entrepôt**. Choisissez **Envoyer** seulement pour les matériaux réellement expédiés.
5. La destination confirme l’arrivée avec **Reçu ici**. Le transit reste distinct du stock disponible.
6. Utilisez **Commencer un inventaire** pour compter physiquement les fournitures. Vérifiez les lignes avant fermeture ; elle corrige leur stock.

## Ce qui se passe ensuite
Vérifiez les quantités disponibles et en transit. Examinez les niveaux faibles et les écarts avant toute nouvelle correction.

## Exemple concret
Dix cartons d’emballage arrivent à MIA : réceptionnez dix unités de la bonne fourniture avec référence fournisseur ou bon. En envoyer quatre à un autre entrepôt crée un transit ; la destination confirme leur arrivée physique. Si le rayon contient cinq unités contre six enregistrées, examinez puis corrigez ou comptez avec motif, sans réception ou transfert fictif.

## Si l’action suivante est indisponible
Les fournitures sont le matériel d’emballage, pas les colis clients. Un ajustement négatif retire du stock : vérifiez signe et entrepôt. Fermer un comptage corrige les lignes comptées ; saisissez les quantités réelles indépendamment de l’attendu. Le transit n’est pas encore disponible à destination.

## Sur cet écran
1. Disponible; 2. Réceptionner des fournitures; 3. Ajuster le stock.

[![Recevoir, déplacer et compter les fournitures](/help/media/operations-v2/fr-supplies-stock.png)](/help/media/operations-v2/fr-supplies-stock.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
