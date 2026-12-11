---
slug: cancel-or-stop-charging
title: Résilier votre abonnement ou arrêter le prélèvement
summary: Résiliez à la fin de la période, gardez votre abonnement, désactivez le prélèvement automatique ou retirez une carte.
section: team-and-company
order: 71
permissions: []
conditions: [owner_or_admin]
routes: []
related: [billing-plan-and-licences, subscription-invoices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/SubscriptionControls.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsPlanEndpoints.cs
updated: 2026-12-03
review: ok
---

Ouvrez **Entreprise**, puis **Facturation, forfait et licences**. La partie **Résiliation et paiement** permet au propriétaire de {brandName} de mettre fin à l’abonnement ou de changer le mode de paiement des factures, sans écrire à personne. Les administrateurs voient la même partie, en lecture seule. Chaque action demande le code d’authentification du propriétaire (ou son mot de passe, si l’entreprise n’en exige pas).

## Résilier à la fin de la période
1. Ouvrez **Résilier à la fin de la période** et lisez ce qui se passe : l’abonnement reste actif jusqu’à la date affichée, puis prend fin, et rien de plus n’est facturé après cette date.
2. Dites pourquoi vous partez si vous le souhaitez ; c’est facultatif.
3. Saisissez votre code et sélectionnez **Résilier à la fin de la période**.

Jusqu’à cette date, tout continue de fonctionner. Si vous changez d’avis, sélectionnez **Garder mon abonnement** avec votre code : il se renouvelle comme avant.

Pendant un essai, le bouton indique **Arrêter l’essai maintenant** : l’essai prend fin aussitôt et rien n’est facturé. Votre espace se ferme alors ; exportez d’abord ce dont vous avez besoin.

Vos données restent disponibles comme le prévoient les conditions : après la fin du compte, vous pouvez demander un export dans les 30 jours.

## Prélèvement automatique
**Prélèvement automatique** indique si la carte enregistrée est débitée à l’échéance d’une facture, et depuis quand vous l’avez accepté.
- Pour l’arrêter, saisissez votre code et sélectionnez **Désactiver le prélèvement automatique**. Chaque facture se paie alors avec **Payer en ligne**.
- Pour le réactiver, payez une facture en ligne et acceptez le prélèvement automatique sur la page de paiement.

## Cartes enregistrées
**Cartes enregistrées** liste chaque carte avec sa marque, ses quatre derniers chiffres et son expiration ; la carte débitée en premier est marquée. Pour en retirer une, saisissez votre code et sélectionnez **Retirer** à côté. Si le prélèvement automatique est actif et qu’il ne reste aucune carte, la facture suivante attend **Payer en ligne**.

## Bon à savoir
- Les numéros de carte ne sont jamais conservés par {brandName} : le prestataire de paiement les garde.
- Les remboursements suivent vos conditions d’utilisation.
- Un changement de forfait prévu au renouvellement est annulé par ce renouvellement si l’abonnement prend fin.
