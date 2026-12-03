---
slug: hub-bundles
title: Groupages de hub
summary: Un groupage de hub transporte toute la zone d’un hub en une seule unité et refuse ce qui appartient à une autre zone.
section: consolidation-and-dispatch
order: 10
permissions: [ops.bundles.manage, ops.bundles.fill]
conditions: []
routes: []
related: [branches-and-warehouses, forwarding-from-a-hub]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/NewBundleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/FillBundlePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/InnerBundlesPanel.razor
updated: 2026-11-05
review: needs-review
---

Un groupage de hub transporte tout ce que {brandName} envoie vers la zone d’un hub en une seule unité : les colis seuls pour le hub et ses villes, et les groupages fermés pour les villes. Il voyage jusqu’au hub, où il est ouvert et son contenu trié. Le scan refuse ce qui va vers une autre zone et nomme la ville et le hub qui la dessert, afin qu’aucun colis ne parte vers le mauvais hub.

## Étapes
1. Vérifiez que chaque ville indique son hub dans **Desservi via**, dans **Adresses**. Une ville qui n’est pas desservie via le hub n’est pas dans sa zone.
2. Dans **Groupages**, sous **Nouveau groupage**, choisissez l’entrepôt qui reçoit les colis. Dans **Destination**, choisissez la zone du hub sous **Zones de hub**, puis le service et la règle de taille, et choisissez **Ouvrir le groupage**.
3. Choisissez **Remplir un groupage** et scannez chaque colis de la zone. Un colis pour une autre zone est refusé, avec sa ville et son hub nommés.
4. Pour envoyer les colis d’une ville en une seule unité, préparez d’abord un groupage pour cette ville, fermez-le, puis scannez son numéro dans le groupage de hub. Un carton pour une ville va d’abord dans le groupage de cette ville.
5. Tant que le groupage de hub est ouvert, un groupage à l’intérieur ressort avec **Retirer le groupage** sous **Groupages à l’intérieur**.
6. Fermez le groupage de hub avec son poids et ses dimensions, et mettez-le sur une expédition vers le hub.

## Et ensuite
Au hub, le groupage de hub s’ouvre dès qu’il est scanné. Les groupages à l’intérieur restent fermés et attendent dans **À réexpédier**, comme les colis pour les villes. Un groupage à l’intérieur ne part jamais seul sur une expédition avant d’arriver au hub.

## Exemple concret
Choisissez la zone de plateforme et scannez seulement les colis, cartons ou lots internes admissibles pour cette zone. Vérifiez l’imbrication avant fermeture. Distinguez identifiants internes et externes pour réception, ouverture et tri au centre.

## Si l’action suivante est indisponible
Un lot de plateforme n’accepte pas toutes destinations. Gardez dehors une unité refusée. Rescanner son contenu en vrac peut contredire l’emballage existant ; suivez l’imbrication proposée et vérifiez le résultat.

## Sur cet écran
1. Entrepôt MIA · Demo receiving warehouse PAP · Port-au-Prince pickup point; 2. Destination PAP · Port-au-Prince pickup point; 3. Service Aérien standard.

[![Groupages de hub](/help/media/operations-v2/fr-hub-bundles.png)](/help/media/operations-v2/fr-hub-bundles.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
