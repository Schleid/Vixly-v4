---
slug: account-payments
title: Recevoir un paiement sur un compte crédit
summary: Un client avec un compte crédit paie le montant de son choix sur le compte : il règle d'abord les débits les plus anciens, et le client reçoit un reçu.
section: at-the-counter
order: 50
permissions: [ops.payments.take]
conditions: []
routes: []
related: [credit-settings, payment-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/AccountPaymentDeskPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Cashier/AccountPaymentPage.razor
  - src/Operations/Vixly.Operations.Domain/Billing/OperationsAccountPayment.cs
updated: 2026-11-11
review: needs-review
---

Un client qui a un compte crédit chez {brandName} ne paie pas chaque facture. Les factures sont portées au compte, et le client paie le compte : n'importe quel montant, à tout moment, avec un ou plusieurs moyens de paiement. Vous ne choisissez jamais les factures réglées.

## Étapes
1. Ouvrez **Caisse** et trouvez le client. Quand il a un compte crédit, la page affiche le solde du compte avec **Recevoir un paiement**. Vous pouvez aussi partir de la page du compte crédit du client.
2. Lisez le **Solde**, ce qui est en retard et ce qui reste disponible.
3. Tapez le montant, ou utilisez un bouton pour remplir tout le solde ou seulement le retard. Tout montant jusqu'au solde est accepté.
4. Choisissez comment le client paie : espèces (indiquez la somme remise pour voir la monnaie), chèque, Zelle, virement ou les moyens propres à votre entreprise. Ajoutez une ligne pour chacun si le client paie de plusieurs façons.
5. Si vous encaissez à plusieurs endroits, choisissez lequel sous **Reçu à**. Les espèces vont dans votre caisse ouverte à cet endroit.
6. Choisissez **Recevoir le paiement**. Le reçu s'ouvre ; **Imprimer le reçu** donne une copie au client.

## Où va l'argent
Le paiement règle d'abord les intérêts, si votre entreprise en facture, puis les débits à l'échéance la plus ancienne. Le dernier peut être réglé en partie. Le reçu liste chaque facture réglée, ce qui y a été porté et ce qui reste, avec le solde avant et après.

## Bon à savoir
- Une facture portée au compte affiche **Porté au compte** et n'a pas de bouton de paiement à elle.
- Zelle et les virements attendent dans **Paiements à vérifier** qu'une autre personne confirme l'arrivée de l'argent. Confirmer une ligne du paiement la confirme sur chaque facture réglée.
- Le client reçoit le reçu par courriel, dans sa langue.
- Les clients peuvent aussi payer leur compte eux-mêmes sur le portail, par carte, Zelle ou virement, selon ce que votre entreprise y propose. Ces paiements apparaissent dans la même liste, avec leurs reçus.
- Un paiement au-dessus du solde est refusé pour l'instant : encaissez ce qui est dû.
- Le paiement par carte sur le compte n'est pas encore disponible à la caisse.
- La page du compte liste les derniers paiements ; chacun ouvre son reçu. Le relevé mensuel montre les paiements reçus dans le mois.
- Seules les personnes qui encaissent voient **Recevoir un paiement**.

## Exemple concret
Avec un solde de 100 et un versement de 30, saisissez 30 sur compte avec les lignes correspondantes. Lisez le reçu d’affectation, sans choisir vous-même une expédition. Un virement en attente peut toucher plusieurs factures : vérifiez reçu et confirmation ensemble.

## Si l’action suivante est indisponible
Une facture déjà imputée ne se repaie pas individuellement. Un montant supérieur au solde est refusé. Les cartes du portail et les moyens actuels de la caisse des comptes diffèrent.

## Sur cet écran
1. Mode Espèces Virement bancaire; 2. Montant; 3. Espèces remises.

[![Recevoir un paiement sur un compte crédit](/help/media/operations-v2/fr-account-payments.png)](/help/media/operations-v2/fr-account-payments.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
