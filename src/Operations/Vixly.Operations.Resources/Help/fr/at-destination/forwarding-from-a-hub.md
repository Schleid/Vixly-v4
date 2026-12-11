---
slug: forwarding-from-a-hub
title: Réexpédier depuis un hub
summary: Au hub, un groupage de hub est ouvert et trié, et ce qui repart attend dans À réexpédier.
section: at-destination
order: 10
permissions: [ops.bundles.manage, ops.bundles.fill, ops.arrivals.receive]
conditions: []
routes: [/staff/forward]
related: [hub-bundles]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/ForwardPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
updated: 2026-11-05
review: needs-review
---

Dans un hub de {brandName}, un groupage de hub est ouvert et trié. Un colis pour le hub arrive comme d’habitude. Un colis pour une ville et un groupage fermé pour une ville sont en transit au hub, et attendent dans **À réexpédier** jusqu’à leur départ. Un colis ne repart que dans un groupage, même seul, afin que chaque étape ait un scan et un poids.

## Étapes
1. Dans **Arrivées**, ouvrez l’expédition et scannez le groupage de hub. Il est reçu et ouvert.
2. Scannez chaque groupage et chaque colis qui en sort. La page indique s’il est arrivé, s’il poursuit vers sa ville, ou s’il s’agit d’un groupage fermé qui poursuit sa route.
3. Un groupage à l’intérieur pour le hub lui-même s’ouvre comme tout groupage qui finit ici : scannez ses colis.
4. Choisissez **Terminer la réception** une fois tout scanné. Un groupage ou un colis non scanné est noté manquant.
5. Dans **À réexpédier**, examinez ce qui attend pour chaque ville. Pour les colis, commencez un groupage pour la ville, scannez-les dedans et fermez-le.
6. Mettez les groupages de la ville sur une expédition vers cette ville dans **Expéditions**.

## Et ensuite
Le client voit le colis en transit au hub, puis arrivé et prêt dans sa ville. Un colis retenu par la douane ou en attente reste dans **À réexpédier** jusqu’à sa libération.

## Exemple concret
Après réception de l’unité, ouvrez et séparez ce qui termine ici de ce qui poursuit vers les entrepôts finaux. Dans la réexpédition, identifiez destination et prochaine action admissible. Vérifiez contenu et position avant transfert.

## Si l’action suivante est indisponible
Changer la plateforme desservant une destination ne déplace pas le fret en voyage. Le départ initial conserve son historique ; la suite est un autre mouvement. Atteindre un centre n’est pas arriver au destinataire final.

## Sur cet écran
1. Type Box; 2. Taille Remplissage libre Objectif en poids; 3. Objectif (lb).

[![Réexpédier depuis un hub](/help/media/operations-v2/fr-forwarding-from-a-hub.png)](/help/media/operations-v2/fr-forwarding-from-a-hub.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
