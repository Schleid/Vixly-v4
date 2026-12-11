---
slug: fill-a-bundle
title: Scanner les colis dans un lot
summary: Le poste de remplissage enregistre les colis placés dans un lot chez votre entreprise.
section: consolidation-and-dispatch
order: 20
permissions: [ops.bundles.fill]
conditions: []
routes: [/staff/bundles/fill, /staff/bundles/{bundleId:guid}/fill]
related: [bundles, hub-bundles]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/FillBundlePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsBundleEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Le poste de remplissage enregistre les colis placés dans un lot chez {brandName}. Lisez chaque résultat avant de déplacer le colis suivant.

## Étapes
1. Ouvrez **Remplir un groupage**, scannez le code du lot ou carton dans **Scannez le code-barres du groupage ou du carton** puis **Ouvrir**.
2. Comparez numéro, service et destination avec l’étiquette physique.
3. Scannez l’identifiant du colis dans **Scannez un colis** puis **Ajouter** ou la touche Entrée du lecteur.
4. Lisez le résultat et **Dernier scan**. Destination incorrecte, impayé ou blocage peuvent empêcher l’ajout.
5. Gardez les colis refusés hors du lot. Examinez tout avertissement d’expédition répartie avant de continuer.
6. Utilisez **Un autre groupage** pour changer de lot. Si un retrait est proposé, retirez aussi le colis physique.

## Ce qui se passe ensuite
La liste et le remplissage sont mis à jour après les scans acceptés. Scanner ne ferme pas le lot et ne l’expédie pas.

## Exemple concret
Ouvrez BD-DEMO-001 par son code puis scannez l’identifiant entrepôt de chaque carton entrant. Après acceptation, comparez dernier résultat et contenu au carton en main. Pour changer de lot, ouvrez d’abord le nouveau ; rester sur l’ancien écran enregistre le mauvais emballage physique.

## Si l’action suivante est indisponible
Service, destination, impayé ou blocage peuvent refuser un scan. Ne placez pas le carton refusé en attendant de corriger. Un avertissement d’expédition répartie exige une décision. Retirer du dossier exige aussi de retirer physiquement le carton.

## Sur cet écran
1. Scannez un colis; 2. Ajouter; 3. Retirer.

[![Scanner les colis dans un lot](/help/media/operations-v2/fr-fill-a-bundle.png)](/help/media/operations-v2/fr-fill-a-bundle.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
