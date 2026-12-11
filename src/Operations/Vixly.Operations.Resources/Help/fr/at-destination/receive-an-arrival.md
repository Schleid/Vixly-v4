---
slug: receive-an-arrival
title: Recevoir une arrivée dans votre entrepôt
summary: La réception à destination enregistre le chargement arrivé physiquement pour votre entreprise.
section: at-destination
order: 10
permissions: [ops.arrivals.receive]
conditions: []
routes: [/staff/arrivals, /staff/arrivals/{dispatchId:guid}]
related: [arrival-discrepancies, customs, forwarding-from-a-hub]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La réception à destination enregistre le chargement arrivé physiquement pour {brandName}. Elle diffère du scan de réception transporteur à l’origine.

## Étapes
1. Ouvrez les arrivées, choisissez votre entrepôt puis le départ concerné.
2. Comparez numéro, origine et lots attendus aux documents et au chargement.
3. Scannez chaque lot arrivé avec **Numéro de groupage, de carton ou de colis** et **Scanner**. Lisez chaque résultat.
4. Ouvrez avec **Ouvrir** les lots terminant ici puis scannez leurs colis. Suivez le guide de transit pour le chargement poursuivant son trajet.
5. Vérifiez colis présents, lots non reçus et écarts. Ne scannez jamais un objet absent comme reçu.
6. Choisissez **Terminer** une fois la réception physique terminée et examinez les écarts produits.

## Ce qui se passe ensuite
La réception ne supprime pas blocages douaniers, impayés ou autres retenues. Les manquants et surplus s’examinent dans les écarts.

## Exemple concret
À PAP, ouvrez le départ déchargé, scannez chaque lot et comparez attendu et reçu. Ouvrez les unités terminant à PAP et scannez leurs colis. Le transit en plateforme suit son propre parcours. Terminez après contrôle physique ; les manquants désignent l’attendu non scanné. Un surplus demande enquête, pas ajout de marchandises sans rapport.

## Si l’action suivante est indisponible
Ouvrir un lot et recevoir un colis diffèrent de l’arrivée d’une étape transport. Un scan tardif peut recevoir et résoudre un manquant : vérifiez l’écart actuel avant une autre décision. La réception seule ne lève ni douane ni impayés.

## Sur cet écran
1. Numéro de groupage, de carton ou de colis; 2. Issue; 3. Note.

[![Recevoir une arrivée dans votre entrepôt](/help/media/operations-v2/fr-receive-an-arrival.png)](/help/media/operations-v2/fr-receive-an-arrival.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
