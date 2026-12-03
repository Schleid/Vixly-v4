---
slug: invoices
title: Retrouver et lire une facture
summary: Les factures indiquent les frais de votre entreprise, les paiements et le solde.
section: money
order: 50
permissions: [ops.invoices.view]
conditions: []
routes: [/staff/invoices, /staff/invoices/{invoiceId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoicesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoicePage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Billing/GetOperationsInvoice/GetOperationsInvoiceUseCase.cs
updated: 2026-11-11
review: needs-review
---

Les factures indiquent les frais de {brandName}, les paiements et le solde. Elles correspondent à une expédition ou une commande de fournitures.

## Étapes
1. Ouvrez **Factures** et utilisez **Numéro de facture, d’expédition ou de commande, code, nom ou téléphone du client**.
2. Choisissez **Rechercher** et vérifiez le filtre d’état avant de conclure à une absence.
3. Ouvrez le numéro correspondant. Comparez client, entrepôt et référence d’expédition ou de commande.
4. Lisez lignes, taxes, totaux, paiements et solde. Distinguez les paiements en attente des paiements confirmés.
5. Utilisez **PDF de la facture** pour consulter le document. Vérifiez son numéro avant de le transmettre par votre procédure habituelle.
6. Utilisez seulement les actions proposées ; encaissements, avoirs et remboursements ont leurs propres guides.

## Ce qui se passe ensuite
Consulter une facture n’encaisse pas d’argent et ne libère pas de colis. Le solde et les conditions de l’expédition déterminent la suite.

## Exemple concret
Retrouvez la facture avec le numéro d’expédition d’Ana puis comparez client, entrepôt, référence, fret, fournitures, taxes, avoirs, paiements et solde. Ouvrez le PDF pour le document émis. Si un avoir a ensuite été approuvé, consultez aussi son document ; la facture initiale reste l’historique de l’émission, pas un brouillon à remplacer.

## Si l’action suivante est indisponible
Un virement en attente n’est pas un paiement confirmé. Facture client et abonnement de l’entreprise sont distincts. Pour un litige, identifiez ligne et correction avant la demande d’avoir. Télécharger n’encaisse pas et ne prouve pas la remise des biens.

## Sur cet écran
1. Montant à créditer, hors taxe; 2. Motif; 3. Demander un avoir.

[![Retrouver et lire une facture](/help/media/operations-v2/fr-invoices.png)](/help/media/operations-v2/fr-invoices.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
