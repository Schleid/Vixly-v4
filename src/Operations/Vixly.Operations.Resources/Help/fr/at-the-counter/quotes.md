---
slug: quotes
title: Préparer un devis pour un client
summary: Calculer le trajet et les colis puis enregistrer le devis du bon client.
section: at-the-counter
order: 30
permissions: [ops.quotes.create]
conditions: []
routes: [/staff/quotes]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Charges/QuotesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/QuoteInputForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsQuotesEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un devis estime le travail de transport proposé par {brandName}. Il ne reçoit pas les marchandises, ne crée pas une expédition payée et ne garantit pas le prix après mesure réelle. Utilisez la vraie destination et les renseignements disponibles, en distinguant estimation et expédition terminée.

## Étapes
1. Ouvrez **Devis**. Saisissez le code du client identifié ; ses propres tarifs peuvent alors s’appliquer et le devis peut être enregistré.
2. Choisissez origine, destination, remise et service. Comparez tous les services proposés uniquement si cette comparaison est utile.
3. Saisissez poids, dimensions, valeur déclarée et contenu dans les unités et la devise affichées. Complétez les types d’articles ou suppléments concernés. Les lignes sans poids sont ignorées.
4. Choisissez **Chiffrer** et vérifiez le calcul du service voulu.
5. Si proposé pour ce client, vérifiez le total préférentiel éventuel, sa justification et la durée de validité, puis choisissez **Enregistrer le devis**.

## Et ensuite
Vérifiez le devis enregistré et sa validité. Utilisez le PDF ou l’envoi au client après avoir contrôlé destinataire et contenu. Recalculez si trajet ou colis changent ; un ancien devis ne prouve pas que les cartons actuels sont mesurés ou payés.

## Exemple concret
Calculez un carton avec poids et dimensions réels, origine, destination, livraison et service. Identifiez Ana d’abord si son tarif particulier doit s’appliquer et le devis être enregistré. Vérifiez poids facturable, fret, suppléments, assurance et total après calcul. Corrigez la quantité d’un supplément déclenché par la déclaration si les marchandises l’exigent. Enregistrez pour Ana après confirmation du trajet et contenu.

## Si l’action suivante est indisponible
Un devis n’est ni colis reçu, ni expédition réservée, ni facture payée. Tarif absent, mauvaise destination ou liste client peuvent expliquer un montant inattendu. Vérifiez données et date d’effet avant de promettre un total. Les cartons, marchandises ou services réels peuvent modifier le prix final.

## Sur cet écran
1. De (lieu de dépôt) Toute origine MIA · Miami receiving warehouse · Doral, US Port-au-Prince pickup point · Por; 2. Vers Port-au-Prince pickup point · Port-au-Prince, HT; 3. Service Tous les services proposés.

[![Préparer un devis pour un client](/help/media/operations-v2/fr-quotes.png)](/help/media/operations-v2/fr-quotes.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
