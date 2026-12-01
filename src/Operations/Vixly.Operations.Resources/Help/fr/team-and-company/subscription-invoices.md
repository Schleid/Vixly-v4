---
slug: subscription-invoices
title: Lire les factures de votre abonnement
summary: La facturation d’abonnement concerne le compte de service de votre entreprise.
section: team-and-company
order: 70
permissions: [ops.company.view]
conditions: []
routes: []
related: [plan-shipments, licences-and-devices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/BillingPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCompanyEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La facturation d’abonnement concerne le compte de service de {brandName}. Elle est distincte des factures adressées aux clients expéditeurs.

## Étapes
1. Ouvrez **Facturation** depuis l’espace entreprise.
2. Vérifiez formule, période, renouvellement ou fin et licences utilisées.
3. Retrouvez le numéro dans **Factures**. Comparez émission, échéance, total et solde.
4. Ouvrez le document proposé et vérifiez sa période de facturation.
5. Utilisez **Payer en ligne** seulement pour un paiement voulu et proposé. Vérifiez les détails externes avant de payer. La page de paiement s’ouvre d’elle-même ; sinon, sélectionnez **Continuer vers le paiement**.
6. Revenez vérifier l’état enregistré ; ouvrir la page de paiement ne règle pas la facture.

## Ce qui se passe ensuite
Les factures d’abonnement échues et les soldes d’expédition clients sont distincts. N’utilisez pas la caisse des clients pour régler l’abonnement de l’entreprise.

## Exemple concret
Retrouvez la facture d’abonnement de la bonne période et comparez numéro, dates, total et solde. Distinguez formule/licences et frais expédiés aux clients. Pour payer, vérifiez destination et montant en ligne, suivez le parcours puis revenez vérifier l’état.

## Si l’action suivante est indisponible
Ouvrir une page ne confirme pas le paiement. La facture d’expédition client se règle à sa caisse ; l’abonnement est ici. Ne saisissez pas ce numéro comme facture client et n’enregistrez pas d’espèces sans rapport pour effacer le solde.

## Sur cet écran
1. Payer en ligne.

[![Lire les factures de votre abonnement](/help/media/operations-v2/fr-subscription-invoices.png)](/help/media/operations-v2/fr-subscription-invoices.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
