---
slug: take-a-payment
title: Encaisser un paiement à la caisse
summary: Utilisez la caisse pour régler une facture de votre entreprise.
section: money
order: 10
permissions: [ops.payments.take]
conditions: []
routes: [/staff/cashier, /staff/cashier/invoices/{invoiceId:guid}]
related: [cash-drawers, confirm-zelle-and-transfers, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashierInvoicePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCashierEndpoints.cs
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/GetOperationsCashierInvoice/GetOperationsCashierInvoiceUseCase.cs
updated: 2026-11-11
review: needs-review
---

Utilisez la caisse pour régler une facture de {brandName}. Un versement sur compte suit son propre parcours.

## Étapes
1. Ouvrez **Caisse**, saisissez les renseignements du client ou de la facture et choisissez **Rechercher**.
2. Vérifiez le client et ouvrez **Payer** à côté de la facture concernée.
3. Vérifiez le solde. Choisissez **Mode**, saisissez **Montant** et la référence si nécessaire.
4. Pour les espèces, utilisez votre tiroir ouvert dans cet entrepôt et indiquez les espèces reçues. Les lignes doivent couvrir toute la facture.
5. Si une carte est proposée, traitez-la en dernier pour le montant restant. Suivez les instructions de la page ou du lecteur.
6. Choisissez **Encaisser** pour le paiement sans carte applicable et vérifiez le résultat avant le client suivant.

## Ce qui se passe ensuite
Un virement en attente de confirmation ne constitue pas des fonds confirmés. Vérifiez l’état et le solde ; la saisie seule ne garantit pas la remise des colis.

## Exemple concret
Pour une facture de 30, le client peut donner 20 en espèces et régler les 10 restants par un autre moyen proposé. Distinguez montant affecté à la facture et espèces réellement remises, utilisées pour calculer la monnaie. Ajoutez la ligne et vérifiez le reste avant la suivante. La carte se traite en dernier pour le solde. Vérifiez paiement enregistré et reçu plutôt qu’une page ouverte ou un bouton pressé.

## Si l’action suivante est indisponible
Les espèces nécessitent votre tiroir ouvert dans l’entrepôt payeur. Le paiement de facture doit couvrir le solde ; les versements sur crédit suivent leur propre caisse et peuvent porter sur un autre montant admissible. Zelle et virements peuvent attendre confirmation. N’annoncez pas des fonds confirmés avant l’état correspondant.

## Sur cet écran
1. Mode Espèces Virement bancaire; 2. Montant; 3. Espèces remises.

[![Encaisser un paiement à la caisse](/help/media/operations-v2/fr-take-a-payment.png)](/help/media/operations-v2/fr-take-a-payment.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
