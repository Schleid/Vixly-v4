---
slug: arrival-discrepancies
title: Examiner les manquants et surplus à l’arrivée
summary: Les écarts signalent un chargement différent de l’arrivée attendue chez votre entreprise.
section: at-destination
order: 30
permissions: [ops.arrivals.receive]
conditions: []
routes: [/staff/arrivals/discrepancies]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/DiscrepanciesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/DiscrepancyRows.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les écarts signalent un chargement différent de l’arrivée attendue chez {brandName}. Examinez les colis physiques avant de décider.

## Étapes
1. Ouvrez **Écarts** puis **Ouverts seulement**. Utilisez **Tous** pour les anciens cas.
2. Comparez numéro, type d’écart, départ et entrepôt.
3. Vérifiez réception, documents et rangement physique. Un scan oublié ne signifie pas automatiquement perte.
4. Sur une ligne avec commandes, choisissez **Issue** conforme à l’enquête.
5. Renseignez **Note** avec preuves et action. Déclarez perdu seulement un manquant lorsque cette option est proposée et confirmée.
6. Choisissez **Résoudre** et vérifiez le nouvel état. Gardez la référence pour transmettre le suivi.

## Ce qui se passe ensuite
Un résultat perdu peut avertir le client selon les réglages. La clôture décrit les faits établis et ne doit pas masquer un écart non résolu.

## Exemple concret
Le manifeste prévoit deux lots et un seul arrive. Vérifiez numéro, départ, remise au transporteur et zone de déchargement. Si le second arrive plus tard, recevez-le par scan normal et examinez l’écart actualisé. Si l’enquête établit une perte, choisissez perdu avec note factuelle ; résolu doit correspondre à un fait établi.

## Si l’action suivante est indisponible
Perdu et résolu sont différents. Perdu peut créer une exception client et un avis : ne l’utilisez pas pour un simple scan non étudié. Séparez les surplus jusqu’à identification. Fermer l’écart ne déplace pas physiquement les biens au bon endroit.

## Sur cet écran
1. Issue; 2. Note; 3. Résoudre.

[![Examiner les manquants et surplus à l’arrivée](/help/media/operations-v2/fr-arrival-discrepancies.png)](/help/media/operations-v2/fr-arrival-discrepancies.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
