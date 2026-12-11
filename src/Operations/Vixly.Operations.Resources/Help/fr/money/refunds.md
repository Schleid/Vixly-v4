---
slug: refunds
title: Rembourser un paiement
summary: Un remboursement rend l’argent après un crédit admissible sur une facture payée chez votre entreprise.
section: money
order: 40
permissions: [ops.payments.refund]
conditions: []
routes: []
related: [credit-notes-and-voids, invoices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceRefundForm.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/RefundOperationsPayment/RefundOperationsPaymentUseCase.cs
updated: 2026-11-11
review: needs-review
---

Un remboursement rend l’argent après un crédit admissible sur une facture payée chez {brandName}. Un avoir seul ne rembourse pas l’argent.

## Étapes
1. Ouvrez la facture concernée et vérifiez paiements et avoirs approuvés.
2. Repérez le formulaire lorsque le solde remboursable existe. Vérifiez le maximum affiché.
3. Choisissez **Mode** et saisissez **Montant** sans dépasser le solde remboursable.
4. Renseignez **Motif** et **Référence** si nécessaire. Pour les espèces, utilisez votre tiroir ouvert dans l’entrepôt de la facture.
5. Vérifiez client, moyen et montant, puis choisissez **Rembourser** uniquement pour le remboursement réellement effectué.
6. Vérifiez le remboursement enregistré et le solde restant avant une nouvelle opération.

## Ce qui se passe ensuite
Le remboursement est rattaché à la facture et au tiroir-caisse si nécessaire. Il ne crée pas un second avoir.

## Exemple concret
Une facture de 30 est payée puis reçoit un avoir approuvé de 5. Le montant remboursable est 5, pas 30. Ouvrez le formulaire, choisissez un moyen proposé, saisissez au plus 5 et indiquez motif et référence. Pour les espèces, rendez réellement l’argent depuis votre propre tiroir ouvert dans l’entrepôt payeur, puis vérifiez le remboursement enregistré.

## Si l’action suivante est indisponible
Un avoir seulement demandé ne crée pas de solde remboursable. Une facture réduite avant paiement peut ne rien devoir rendre. Vérifiez les remboursements précédents avant de réessayer après interruption. Le dossier décrit un remboursement réel ; enregistrer une référence n’envoie pas un virement. Pour une carte proposée, lisez le résultat fournisseur.

## Sur cet écran
1. Mode Espèces Virement bancaire; 2. Montant; 3. Motif.

[![Rembourser un paiement](/help/media/operations-v2/fr-refunds.png)](/help/media/operations-v2/fr-refunds.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
