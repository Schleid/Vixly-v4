---
slug: subscriptions
title: Modifier le forfait et les licences d’une entreprise
summary: Prévisualiser un changement et expliquer son application, le paiement et le renouvellement.
section: commercial
order: 20
permissions: [platform.subscriptions.view, platform.subscriptions.manage]
conditions: []
routes: [/subscriptions]
related: [company-page, licences-and-devices]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscription.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionForm.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantLimits.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionActions.razor
  - src/Platform/Vixly.Platform.Domain/Subscriptions/PlatformSubscription.cs
  - src/Platform/Vixly.Platform.Application/Messaging/PlatformSubscriptionBillingHandler.cs
updated: 2026-12-10
review: needs-review
---

La section **Abonnement** de l’entreprise permet d’examiner ou modifier son forfait Vixly. Vérifiez l’entreprise, la durée, le renouvellement, les licences achetées et les appareils qui les occupent.

## Prévisualiser une modification du personnel
1. Choisissez **Changer de forfait, de durée ou de licences** lorsque proposée.
2. Sélectionnez **Forfait**, **Durée** et le total de **Licences** souhaité, pas le nombre à ajouter.
3. Choisissez **Aperçu**. Vérifiez le montant immédiat, celui de la prochaine période et la date d’effet. Une prévisualisation n’applique rien.
4. Après vérification, choisissez **Confirmer** et confirmez votre identité si demandé. Vérifiez l’abonnement enregistré.

Une augmentation admissible effectuée par Control s’applique immédiatement par le processus du personnel. Une réduction ou un changement de durée attend le renouvellement. Fiez-vous à la prévisualisation, pas au nom du forfait. Utilisez **Annuler le changement prévu** pour conserver l’arrangement actuel.

## Demandes dans Operations
Le propriétaire et les administrateurs prévisualisent leurs changements dans Facturation, forfait et licences. Une augmentation facturée immédiatement attend le paiement de sa facture avant de devenir utilisable. Sans paiement à l’échéance, le changement est annulé. Aucun autre changement ne peut être demandé pendant cette attente. Distinguez ce parcours de celui du personnel décrit ci-dessus.

## Réductions et limites
Une réduction peut être programmée même si trop d’appareils occupent encore des licences. Il faut réellement les libérer avant le renouvellement; les demandes en attente comptent toujours. Si la cible n’est pas atteinte, la réduction est annulée, le forfait actuel reste et le Propriétaire reçoit un e-mail.

Au-delà de la limite en vigueur, l’ajout de licences et d’appareils est restreint. Au renouvellement, les licences inutilisées dépassant la limite sont retirées, mais celles occupées restent facturables. Par exemple, huit achetées, six occupées et une limite de cinq donnent six licences renouvelées. Vérifiez les limites particulières autorisées avant de conseiller l’entreprise; Operations affiche la limite effective sans son origine interne.

## Une version plus récente du forfait
Une entreprise garde la version de son forfait jusqu’à son prochain renouvellement, même après la publication d’une version plus récente. Quand la version plus récente ne fait qu’ajouter des modules ou relever des limites, un membre du personnel autorisé à gérer les abonnements peut la donner tout de suite : choisissez **Donner la dernière version maintenant**, saisissez le motif et confirmez votre identité. L’entreprise reçoit aussitôt les nouveaux modules et limites (Operations les voit dans les 5 minutes) ; son prix reste le même jusqu’au renouvellement. Aucune facture ni aucun e-mail ; l’historique de l’abonnement l’enregistre. Quand la version plus récente retire un module ou baisse une limite de l’entreprise, l’action n’est pas proposée et le changement attend le renouvellement.

## Essais
La première facture d'une entreprise est émise au début de son essai et est due le dernier jour de l'essai. Rien n'est prélevé avant, et l'entreprise garde l'usage complet d'Operations jusqu'à l'échéance. Prolonger l'essai déplace l'échéance ; y mettre fin plus tôt rend la facture due tout de suite. Un changement fait ici pendant l'essai garde l'essai et émet à nouveau la facture pour le nouveau montant. Annuler pendant l'essai annule la facture. Si l'entreprise paie en avance, sa période payée commence quand même à la fin de l'essai. Si elle ajoute elle-même des licences pendant l'essai, elle les paie tout de suite, et l'essai prend fin quand cette facture est payée.
