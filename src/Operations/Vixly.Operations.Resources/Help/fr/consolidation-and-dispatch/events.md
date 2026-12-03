---
slug: events
title: Lire et enregistrer les événements
summary: Les événements expliquent le parcours d’un colis, d’une expédition ou d’un départ chez votre entreprise.
section: consolidation-and-dispatch
order: 60
permissions: [ops.events.view, ops.events.add]
conditions: []
routes: [/staff/events, /staff/events/{kind}/{id:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Events/EventsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Events/EventTimelinePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsEventEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les événements expliquent le parcours d’un colis, d’une expédition ou d’un départ chez {brandName}. Consultez l’historique avant tout ajout.

## Étapes
1. Ouvrez les événements et retrouvez l’objet par son numéro.
2. Ouvrez son historique et vérifiez type, numéro, dates et entrepôt.
3. Utilisez filtres et pagination pour distinguer les anciennes entrées des événements non réalisés.
4. Si le formulaire est proposé, choisissez événement et cause réels, puis heure, lieu et note demandés.
5. Vérifiez les informations visibles au client séparément des notes internes avant de soumettre l’action proposée.
6. Relisez l’historique obtenu. N’enregistrez pas de départ, livraison ou exception uniquement pour compléter le suivi.

## Ce qui se passe ensuite
Visibilité et notifications suivent l’événement et les réglages de l’entreprise. Une note ne remplace pas réception, départ ou preuve de livraison.

## Exemple concret
Pour un retard, ouvrez le numéro exact et lisez les événements dans l’ordre, internes et visibles au client selon la vue. Pour une exception réelle, choisissez événement, cause, heure et lieu puis une explication factuelle adaptée au public. Vérifiez l’entrée avant de communiquer le suivi.

## Si l’action suivante est indisponible
Une note ne doit pas inventer arrivée ou départ. Les mouvements s’établissent par réception, transport ou livraison. Un événement de départ peut toucher plusieurs colis : vérifiez type et numéro. Les informations internes de transporteur ou lot ne sont pas automatiquement publiques.

## Sur cet écran
1. Note (personnel seulement); 2. Cause (retard ou incident) — à choisir pour un retard ou un incident —; 3. Ligne pour le client (facultatif).

[![Lire et enregistrer les événements](/help/media/operations-v2/fr-events.png)](/help/media/operations-v2/fr-events.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
