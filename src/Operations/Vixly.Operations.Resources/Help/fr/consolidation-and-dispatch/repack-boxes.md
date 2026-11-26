---
slug: repack-boxes
title: Préparer un carton de regroupement
summary: Un carton contient les colis d’une expédition consolidée chez votre entreprise.
section: consolidation-and-dispatch
order: 30
permissions: [ops.bundles.manage, ops.bundles.fill]
conditions: []
routes: [/staff/bundles/boxes, /staff/bundles/boxes/{boxId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/RepackBoxesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/RepackBoxPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsBundleEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un carton contient les colis d’une expédition consolidée chez {brandName}. Respectez le mode de consolidation choisi pour l’expédition.

## Étapes
1. Ouvrez les expéditions consolidées depuis les lots et retrouvez l’expédition.
2. Vérifiez son mode. Si la commande est proposée, changez-le seulement avant le début de l’emballage.
3. Pour un reconditionnement, choisissez **Commencer le carton** si proposé ou ouvrez le carton existant.
4. Comparez liste attendue et colis physiques. Scannez chaque colis avec **Scannez un colis** et **Ajouter**.
5. Vérifiez le nombre à l’intérieur et retirez tout contenu incorrect physiquement et dans le dossier si proposé.
6. Une fois terminé, saisissez poids emballé et dimensions réels, choisissez **Fermer** puis **Imprimer l’étiquette**.

## Ce qui se passe ensuite
Le carton fermé peut suivre le parcours de mise en lot. Une position en rayon ou dans un lot aide à retrouver un colis, sans prouver sa présence dans ce carton.

## Exemple concret
Ouvrez l’expédition consolidée en reconditionnement. Commencez son carton puis scannez les colis attendus en vérifiant présent contre total. Si un colis est en rayon, retrouvez-le et vérifiez l’identifiant. Pesez et mesurez le carton extérieur terminé, fermez-le puis utilisez son code à la mise en lot.

## Si l’action suivante est indisponible
Garder les cartons d’origine ensemble et reconditionner dans un nouveau carton sont différents. Changez de méthode seulement tant que proposé. Un colis déjà emballé ou mis en lot ne se réaffecte pas en le présentant comme une autre expédition. Fermer le carton n’expédie pas son contenu.

## Sur cet écran
1. Scannez un colis; 2. Ajouter; 3. Poids brut (lb).

[![Préparer un carton de regroupement](/help/media/operations-v2/fr-repack-boxes.png)](/help/media/operations-v2/fr-repack-boxes.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
