---
slug: bundles
title: Constituer et fermer un lot
summary: Les lots regroupent les colis admissibles pour le transport chez votre entreprise.
section: consolidation-and-dispatch
order: 10
permissions: [ops.bundles.manage]
conditions: []
routes: [/staff/bundles, /staff/bundles/{bundleId:guid}]
related: [fill-a-bundle, hub-bundles, repack-boxes]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/NewBundleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/BundlePage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Bundles/GetOperationsBundle/GetOperationsBundleUseCase.cs
updated: 2026-11-11
review: needs-review
---

Les lots regroupent les colis admissibles pour le transport chez {brandName}. Fermer un lot termine l’emballage, sans prouver son départ.

## Étapes
1. Ouvrez **Groupages** puis **Nouveau groupage** pour choisir entrepôt, destination, service, type et base de taille.
2. Saisissez l’objectif dans les unités affichées si nécessaire puis **Ouvrir le groupage**.
3. Vérifiez destination et service avant de transmettre le lot au poste de remplissage.
4. Examinez colis et expéditions après remplissage. Résolvez refus de scan et écarts avant fermeture.
5. Pesez et mesurez le lot emballé. Saisissez poids brut et dimensions réels puis **Fermer**.
6. Utilisez **Imprimer l’étiquette**. Un lot fermé ne se rouvre pas et n’accepte plus de colis ; l’annulation proposée exige un motif et un nouveau lot pour recommencer.

## Ce qui se passe ensuite
Le lot fermé peut être choisi pour un départ compatible. Un guide distinct explique lots de transit, destinations suivantes et contenus imbriqués.

## Exemple concret
Regroupez les colis pour la bonne destination et le même service, puis vérifiez listes de colis et expéditions avant fermeture. L’objectif ne remplace pas la pesée de l’unité emballée. Saisissez poids brut et trois dimensions à la fermeture puis imprimez et collez l’étiquette. Gardez numéro et unité physique ensemble jusqu’au départ.

## Si l’action suivante est indisponible
Un lot fermé ne se rouvre pas et n’accepte plus de colis. Si le contenu est faux, utilisez l’annulation proposée avant affectation à un départ et préparez l’unité correcte. Un colis refusé reste physiquement dehors. Fermer l’emballage est distinct du manifeste et du départ du véhicule.

## Sur cet écran
1. Poids brut (lb); 2. Longueur (in); 3. Largeur (in).

[![Constituer et fermer un lot](/help/media/operations-v2/fr-bundles.png)](/help/media/operations-v2/fr-bundles.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
