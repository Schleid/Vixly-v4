---
slug: credit-notes-and-voids
title: Demander ou décider un avoir ou une annulation
summary: Les avoirs corrigent les frais chez votre entreprise ; l’annulation concerne une facture admissible.
section: money
order: 60
permissions: [ops.credits.request, ops.credits.approve]
conditions: []
routes: [/staff/invoices/credits]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceRequestForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceCredits.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/CreditRequestsPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Billing/RequestOperationsCredit/RequestOperationsCreditUseCase.cs
updated: 2026-11-11
review: needs-review
---

Les avoirs corrigent les frais chez {brandName} ; l’annulation concerne une facture admissible. Demandeur et décideur doivent être différents.

## Étapes
1. Ouvrez la facture et examinez lignes, paiements et demandes précédentes.
2. Lorsque le formulaire est proposé, saisissez le montant hors taxe de chaque ligne concernée et **Motif**. Le motif apparaît sur le document.
3. Choisissez **Demander un avoir** ; utilisez **Demander l’annulation de la facture** seulement si l’annulation complète est proposée et justifiée.
4. Pour décider, ouvrez les demandes en attente et vérifiez facture, montants et motif. Ne décidez pas votre propre demande.
5. Si les commandes sont proposées, choisissez **Approuver** ou renseignez **Note (en cas de refus)** puis **Refuser**.
6. Vérifiez l’état final et le document avant d’annoncer la correction au client.

## Ce qui se passe ensuite
Une demande n’est pas une approbation. Un avoir sur une facture payée peut laisser un montant à rembourser séparément.

## Exemple concret
Pour une ligne surfacturée, demandez seulement le montant restant admissible hors taxe sur cette ligne et un motif adapté au document client. Pour annuler entièrement une facture impayée admissible, utilisez la demande d’annulation proposée. Une autre personne examine montant et motif avant décision. Ouvrez le document et vérifiez le solde ; un paiement antérieur peut laisser de l’argent à rembourser.

## Si l’action suivante est indisponible
Vous ne décidez pas votre propre demande. Paiements, avoirs ou demande déjà en attente peuvent masquer certaines annulations. Ne demandez pas un second avoir total pour faciliter un partiel. Un refus s’explique ; une demande encore en attente n’a pas le même effet qu’une correction approuvée.

## Sur cet écran
1. Motif; 2. Demander un avoir.

[![Demander ou décider un avoir ou une annulation](/help/media/operations-v2/fr-credit-notes-and-voids.png)](/help/media/operations-v2/fr-credit-notes-and-voids.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
