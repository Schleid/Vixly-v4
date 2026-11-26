---
slug: confirm-zelle-and-transfers
title: Confirmer les paiements Zelle et les virements
summary: La liste de vérification permet de confirmer l’arrivée réelle des fonds chez votre entreprise.
section: money
order: 30
permissions: [ops.payments.confirm]
conditions: []
routes: [/staff/cashier/verify]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/VerifyPaymentsPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/ListOperationsPaymentsToVerify/ListOperationsPaymentsToVerifyUseCase.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCashierEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La liste de vérification permet de confirmer l’arrivée réelle des fonds chez {brandName}. La déclaration du client ne suffit pas.

## Étapes
1. Ouvrez **Paiements à vérifier** et identifiez le paiement et la facture.
2. Comparez moyen, montant et référence fournie avec les opérations bancaires ou Zelle réelles.
3. Vérifiez chaque ligne en attente séparément. Une capture ou un numéro de confirmation seul ne prouve pas l’encaissement.
4. Renseignez **Référence bancaire, ou pourquoi il n’est pas arrivé** avec la référence bancaire ou la raison précise de l’absence des fonds.
5. Choisissez **Reçu** seulement après vérification ; sinon utilisez **Non reçu** si cette conclusion est correcte.
6. Lisez le nouvel état avant d’annoncer la confirmation à un collègue.

## Ce qui se passe ensuite
La décision met à jour le paiement en attente. D’autres montants impayés ou blocages peuvent encore empêcher la remise des colis.

## Exemple concret
Le client déclare un virement de 30 avec référence DEMO-REFERENCE. Comparez compte destinataire, montant réel et opération bancaire à cette ligne. Notez référence bancaire ou motif du refus puis choisissez reçu ou non reçu. Vérifiez ensuite le solde. Pour un paiement mixte, contrôlez la ligne de virement en attente, pas les espèces déjà confirmées.

## Si l’action suivante est indisponible
Une capture ou notification client est un justificatif, pas la preuve de fonds utilisables reçus par l’entreprise. Non reçu rend le montant de nouveau dû et peut avertir le client. Ne confirmez pas pour débloquer un envoi et ne recommencez pas parce qu’un collègue n’a pas actualisé sa page.

## Sur cet écran
1. Référence bancaire, ou pourquoi il n’est pas arrivé; 2. Reçu; 3. Non reçu.

[![Confirmer les paiements Zelle et les virements](/help/media/operations-v2/fr-confirm-zelle-and-transfers.png)](/help/media/operations-v2/fr-confirm-zelle-and-transfers.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
