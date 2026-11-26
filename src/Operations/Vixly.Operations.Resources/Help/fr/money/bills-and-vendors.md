---
slug: bills-and-vendors
title: Consulter et traiter les factures fournisseurs
summary: Ces factures suivent les dettes de votre entreprise envers transporteurs, agents et fournisseurs.
section: money
order: 100
permissions: [ops.bills.enter, ops.bills.approve, ops.costs.view]
conditions: []
routes: [/staff/bills, /staff/bills/{billId:guid}, /staff/bills/new, /staff/vendors]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Payables/BillsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Payables/BillPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Payables/ListOperationsBills/ListOperationsBillsUseCase.cs
updated: 2026-11-11
review: needs-review
---

Ces factures suivent les dettes de {brandName} envers transporteurs, agents et fournisseurs. Elles sont distinctes des factures clients.

## Étapes
1. Ouvrez **Factures fournisseurs** et vérifiez sommes dues, échues et en attente. Filtrez par état.
2. Ouvrez une facture et comparez fournisseur, numéro, dates, montant et justificatifs.
3. Si la saisie est proposée, choisissez **Nouvelle facture**, indiquez fournisseur, catégorie, dates et montants puis **Enregistrer la facture**.
4. Affectez les coûts aux bons numéros de départ ou d’expédition ; le reste constitue un coût général.
5. Si les commandes sont proposées, examinez la facture d’une autre personne et choisissez **Approuver** ou **Renvoyer (raison requise)** avec le motif requis.
6. Enregistrez uniquement un paiement réellement effectué via **Enregistrer un paiement effectué** si proposé, avec date, moyen, montant et référence réels.

## Ce qui se passe ensuite
Une facture enregistrée peut attendre approbation. Enregistrer un paiement effectué n’envoie pas d’argent au fournisseur. Vérifiez ensuite le solde.

## Exemple concret
Un transporteur facture 120 pour un départ. Choisissez ce fournisseur, recopiez son numéro et ses dates, indiquez le montant et affectez le coût au bon départ. Le loyer reste une charge générale plutôt qu’une expédition sans rapport. Après approbation requise, enregistrez le paiement réellement effectué avec date, moyen et référence puis vérifiez le solde.

## Si l’action suivante est indisponible
Un même numéro du même fournisseur peut être un doublon. Le rédacteur ne devient pas l’autre approbateur lorsque la séparation est exigée. Enregistrer un paiement ne vire pas d’argent. Une mauvaise affectation change le bénéfice : vérifiez départ ou expédition avant enregistrement.

## Sur cet écran
1. De Ana Pierre; 2. Pour Fret Frais de partenaire Douane Manutention et livraison Fournitures achetées Loyer Services publics Autr; 3. Date de facture.

[![Consulter et traiter les factures fournisseurs](/help/media/operations-v2/fr-bills-and-vendors.png)](/help/media/operations-v2/fr-bills-and-vendors.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
