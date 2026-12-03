---
slug: credit-accounts
title: Gérer les comptes de crédit clients
summary: Les comptes suivent le crédit accordé aux clients de votre entreprise.
section: money
order: 70
permissions: [ops.customers.credit]
conditions: []
routes: [/staff/credit, /staff/credit/customers/{customerId:guid}, /staff/credit/charges]
related: [credit-settings, credit-contract, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditAccountsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditAccountPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditChargesPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Credit/GetOperationsCreditAccount/GetOperationsCreditAccountUseCase.cs
updated: 2026-11-11
review: needs-review
---

Les comptes suivent le crédit accordé aux clients de {brandName}. Leur ouverture ne garantit pas l’acceptation de toute charge future.

## Étapes
1. Ouvrez **Comptes de crédit** et retrouvez le compte. Vérifiez les montants dus, disponibles et échus.
2. Pour ouvrir un compte, vérifiez **Code client**, saisissez la limite affichée et **Conditions (jours)**, puis **Ouvrir le compte**.
3. Ouvrez le compte existant pour examiner situation, factures, contrat et état.
4. Pour modifier limite, délai ou état, indiquez le motif requis puis **Enregistrer**. Vérifiez le résultat avant de poursuivre.
5. Utilisez **Relevé (PDF)** si proposé. Traitez les charges dépassant la limite dans la liste de décisions de la page crédit.
6. Orientez les règlements des factures imputées au parcours de versement sur compte ; un autre paiement de facture ne solde pas ce compte.

## Ce qui se passe ensuite
Réglages, état du compte, contrat et limites continuent de régir la facturation. Un client marqué pour crédit sans compte ne peut pas être facturé sur cette seule indication.

## Exemple concret
Avant ouverture pour Ana, vérifiez code client, limite approuvée et délai de règlement. Vérifiez la signature du contrat actuel dans le portail avant d’attendre une imputation de facture. Après une charge, examinez dû, disponible et échu, pas seulement la limite initiale. Pour un dépassement en attente, vérifiez la facture précise et la situation du compte avant décision.

## Si l’action suivante est indisponible
Un compte actif peut refuser une charge : crédit entreprise désactivé, contrat non signé, limite atteinte ou autre condition. Un client seulement marqué crédit sans compte n’est pas prêt à facturer. Le règlement passe par la caisse des comptes ; modifier la limite ne paie pas sa dette.

## Sur cet écran
1. Limite (USD); 2. Conditions (jours); 3. État Actif Suspendu Fermé.

[![Gérer les comptes de crédit clients](/help/media/operations-v2/fr-credit-accounts.png)](/help/media/operations-v2/fr-credit-accounts.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
