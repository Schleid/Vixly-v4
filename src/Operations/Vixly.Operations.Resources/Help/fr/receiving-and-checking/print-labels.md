---
slug: print-labels
title: Imprimer les étiquettes d’expédition en attente
summary: Retrouver les colis dont l’étiquette d’expédition doit être imprimée.
section: receiving-and-checking
order: 20
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels/labels]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/LabelsToPrintPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShippingLabelEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La liste des étiquettes présente les colis de {brandName} attendant une étiquette d’expédition. Elle diffère de l’étiquette d’identification posée à l’arrivée du carton. L’étiquette suit les instructions de l’expédition suivante ; son impression ne constitue ni un départ ni une livraison.

## Étapes
1. Ouvrez **Étiquettes à imprimer** depuis les vues des colis. Sélectionnez l’entrepôt si le filtre est proposé et appliquez la recherche.
2. Lisez l’identifiant du colis et le code client. Vérifiez le carton physique avant d’y coller une étiquette.
3. Si une imprimante d’entrepôt est proposée, choisissez-la dans **Imprimer l'étiquette sur** puis choisissez **Imprimer l’étiquette d’expédition**. Utilisez **Télécharger pour imprimer (PDF)** pour le PDF lorsque cette option est proposée.
4. Utilisez **Les imprimer toutes** après avoir vérifié l’entrepôt, l’imprimante et les colis du lot.
5. Vérifiez les étiquettes réellement imprimées, collez chacune sur le bon carton et lisez le résultat affiché.

## Et ensuite
Une autre condition peut empêcher l’impression. Consultez la fiche plutôt que de répéter la demande. Si les instructions d’expédition changent, certaines étiquettes déjà imprimées doivent être remplacées ; comparez les instructions actuelles avant d’utiliser une ancienne étiquette.

## Exemple concret
Utilisez les étiquettes d’expédition en attente après contrôle et libération du colis. Choisissez entrepôt et imprimante puis imprimez le colis admissible ou le lot proposé. Comparez identifiant, client et service avant de coller chaque étiquette. La petite étiquette d’identification à réception et l’étiquette d’expédition ont des fonctions, imprimantes et formats différents.

## Si l’action suivante est indisponible
Un colis bloqué, en attente d’inspection, sans expédition ou sans modalité de paiement requise peut ne pas avoir d’étiquette d’expédition. Résolvez cette condition dans son parcours ; imprimer ne la supprime pas. Après panne d’imprimante, vérifiez ce qui est sorti avant de relancer un lot pour éviter doublons et inversions.

## Sur cet écran
1. Imprimer l'étiquette sur; 2. Les imprimer toutes.

[![Imprimer les étiquettes d’expédition en attente](/help/media/operations-v2/fr-print-labels.png)](/help/media/operations-v2/fr-print-labels.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
