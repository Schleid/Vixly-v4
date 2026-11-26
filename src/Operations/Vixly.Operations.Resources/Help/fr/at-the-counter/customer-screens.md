---
slug: customer-screens
title: Utiliser les écrans clients au comptoir
summary: Préparer un appareil distinct et y envoyer uniquement le travail du client concerné.
section: at-the-counter
order: 20
permissions: [ops.counter.serve, ops.payments.take]
conditions: []
routes: [/staff/screens]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Screens/ScreensPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Screens/ScreenSendPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsScreenEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un écran client permet au client d’effectuer lui-même les étapes proposées de paiement ou signature chez {brandName}. Il s’agit d’un navigateur destiné au client, pas d’un poste employé supplémentaire. Gardez votre session privée et ne donnez pas au client un navigateur connecté au personnel.

## Étapes
1. Ouvrez **Écrans clients**. Consultez les écrans déjà préparés pour l’entrepôt avant d’en ajouter un.
2. Pour un nouvel écran, choisissez son entrepôt et un nom reconnaissable. Utilisez **Ajouter et obtenir son code** uniquement pour l’appareil physique prévu.
3. Ouvrez l’adresse indiquée sur cet appareil, dans un navigateur sans session employé. Saisissez le code d’association affiché par la configuration. Gardez ce code dans le processus de préparation.
4. À l’étape concernée d’expédition ou de caisse, vérifiez le client et choisissez le bon écran si l’envoi est proposé.
5. Laissez le client faire ses propres choix. Vérifiez le résultat côté personnel ; afficher une page ne prouve pas que paiement ou signature est terminé.

## Et ensuite
Vérifiez l’affichage avant le client suivant. Utilisez les actions d’effacement ou de fin prévues et ne laissez pas les informations précédentes visibles à une autre personne. Un écran non associé doit terminer sa configuration avant utilisation.

## Exemple concret
Nommez la tablette selon son comptoir et entrepôt, ajoutez-la puis obtenez son code. Sur la tablette, utilisez une session non connectée au personnel et saisissez le code à l’adresse affichée. Depuis caisse ou expédition, choisissez le bon écran associé et envoyez seulement le paiement ou la déclaration du client actuel. Le client lit, paie ou signe ; le collègue vérifie le résultat côté personnel.

## Si l’action suivante est indisponible
Si une ancienne visite reste visible, effacez-la avant le client suivant. Un nouveau code remplace l’association précédente ; ce n’est pas une connexion réutilisable du personnel. Ne publiez jamais ce code dans une image d’aide. Envoyer une page ne confirme ni paiement ni signature.

## Sur cet écran
1. Entrepôt MIA · Demo receiving warehouse PAP · Port-au-Prince pickup point; 2. Nom; 3. Ajouter et obtenir son code.

[![Utiliser les écrans clients au comptoir](/help/media/operations-v2/fr-customer-screens.png)](/help/media/operations-v2/fr-customer-screens.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
