---
slug: api-and-webhooks
title: Vérifier l’accès API et les webhooks
summary: L’API permet aux programmes de lire les données de votre entreprise ; les webhooks envoient des événements aux adresses configurées.
section: website-and-integrations
order: 40
permissions: [ops.settings.view]
conditions: [tenant_api]
routes: [/staff/settings/api/]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/ApiSettings/ApiSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/ApiSettings/WebhooksPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsApiSettingsEndpoints.cs
updated: 2026-11-11
review: needs-review
---

L’API permet aux programmes de lire les données de {brandName} ; les webhooks envoient des événements aux adresses configurées. L’API est en lecture seule.

## Étapes
1. Ouvrez **API et webhooks** dans Paramètres.
2. Examinez **Clés d’API**, noms, état et dernière utilisation. Ce sont des identifiants d’entreprise, pas un accès limité à un client.
3. Examinez **Webhooks**, adresses, événements et activation.
4. Consultez **Dernières remises** et les résultats récents avant de supposer la réception.
5. Si les commandes sont proposées, vérifiez programme et destination avant création de clé, ajout d’adresse ou test.
6. Les nouveaux identifiants ne s’affichent qu’une fois. Conservez-les de façon sûre ; jamais dans captures, exemples d’aide ou messages clients.

## Ce qui se passe ensuite
Consulter la liste ne teste pas l’intégration. Révoquer ou désactiver affecte la connexion ; tester ou renvoyer transmet réellement un événement à l’adresse configurée.

## Exemple concret
Identifiez le programme avant création de clé et le service destinataire avant adresse webhook. Nommez clairement la connexion et vérifiez les événements. Conservez tout nouvel identifiant par la procédure sûre de l’entreprise. Pour un problème, vérifiez activation et résultat récent avant test ou renvoi proposé.

## Si l’action suivante est indisponible
Une clé lit les données de l’entreprise, pas un seul client. Tester ou renvoyer transmet un événement à l’adresse. Un endpoint arrêté ou une clé révoquée demande la bonne décision, pas des secrets dans un ticket. L’API lit ; elle ne remplace pas le parcours de modification d’expédition.

## Sur cet écran
1. Adresse; 2. Événements de suivi (reçu, parti, arrivé, prêt, livré…); 3. Ajouter.

[![Vérifier l’accès API et les webhooks](/help/media/operations-v2/fr-api-and-webhooks.png)](/help/media/operations-v2/fr-api-and-webhooks.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
