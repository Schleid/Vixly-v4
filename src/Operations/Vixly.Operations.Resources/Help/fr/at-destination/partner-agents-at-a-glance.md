---
slug: partner-agents-at-a-glance
title: Travailler comme agent partenaire à destination
summary: Votre espace contient le travail à destination confié par votre entreprise.
section: at-destination
order: 70
permissions: [ops.arrivals.receive, ops.customs.record, ops.pickup.release, ops.delivery.plan, ops.delivery.drive]
conditions: [partner_agents]
routes: []
related: [receive-an-arrival, customs, pickup-counter, plan-deliveries, drive-a-route]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/OperationsNavigation.razor
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
updated: 2026-11-11
review: needs-review
---

Votre espace contient le travail à destination confié par {brandName}. Les tâches visibles dépendent de votre rôle et de l’entrepôt partenaire.

## Étapes
1. Connectez-vous avec votre compte et vérifiez l’entrepôt de travail.
2. Utilisez les arrivées pour recevoir les lots et colis réellement présents.
3. Enregistrez les opérations douanières seulement si proposées et fondées sur une décision réelle.
4. Utilisez le retrait pour les remises, avec preuves du destinataire, identifiants et conditions de libération.
5. Si la livraison est proposée, préparez des tournées ou ouvrez les vôtres et enregistrez les résultats réels.
6. Utilisez la caisse seulement si l’entreprise autorise l’argent dans votre entrepôt partenaire. Une action absente ne justifie pas d’utiliser le compte d’un collègue.

## Ce qui se passe ensuite
Distinguez réception à l’origine, arrivée et remise au client. Votre espace ne montre pas les autres dossiers clients, personnel ou réglages. Ouvrez l’aide de la tâche pour les étapes complètes.

## Exemple concret
Le partenaire commence par les arrivées de son entrepôt puis suit douane, retrait ou livraison proposés pour son rôle. Utilisez le guide de chaque transfert. La réception partenaire n’est pas la réception transporteur à l’origine. Si l’encaissement partenaire est activé, suivez la caisse de destination avant remise.

## Si l’action suivante est indisponible
L’espace réduit est voulu, pas une console propriétaire défectueuse. N’utilisez pas un compte général pour les autres clients, personnel ou tarifs. Si l’entrepôt est faux, corrigez l’affectation avant réception ou remise. Gardez références exactes de départ, colis et expédition pour coordination.

## Sur cet écran
1. FRONT OFFICE; 2. OPÉRATIONS D’ENTREPÔT.

[![Travailler comme agent partenaire à destination](/help/media/operations-v2/fr-partner-agents-at-a-glance.png)](/help/media/operations-v2/fr-partner-agents-at-a-glance.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
