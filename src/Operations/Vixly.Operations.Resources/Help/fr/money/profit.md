---
slug: profit
title: Examiner le bénéfice par expédition
summary: La vue compare revenus et coûts affectés aux expéditions de votre entreprise.
section: money
order: 110
permissions: [ops.costs.view]
conditions: []
routes: [/staff/profit]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Payables/ProfitPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Payables/GetOperationsProfit/GetOperationsProfitUseCase.cs
updated: 2026-11-11
review: needs-review
---

La vue compare revenus et coûts affectés aux expéditions de {brandName}. Les estimations transporteur peuvent changer à réception des factures réelles.

## Étapes
1. Ouvrez **Marge par envoi** et choisissez la période de facturation avec **Du** et **Au**.
2. Choisissez **Afficher** pour charger cette période.
3. Comparez revenus, coût transporteur, autres coûts directs, bénéfice et marge. Lisez les indications de coût estimé ou d’absence de départ.
4. Ouvrez le numéro d’expédition pour examiner le dossier plutôt qu’interpréter un total isolé.
5. Vérifiez les totaux et distinguez coût manquant et coût nul confirmé. Les revenus excluent taxes de vente, droits et taxes locales gouvernementales.
6. Choisissez **Télécharger le CSV** pour exporter la même période. Vérifiez les dates avant d’utiliser cette copie ailleurs.

## Ce qui se passe ensuite
La vue affiche un calcul ; elle ne corrige ni facture fournisseur ni frais d’expédition. Corrigez les dossiers sources par leur parcours habituel.

## Exemple concret
Sur la période facturée choisie, une expédition a 30 de revenu, 12 de transport et 3 d’autres coûts directs : bénéfice 15 avant charges générales sans rapport. Lisez les indications de coût estimé ou d’absence de départ. Après affectation de la facture réelle du transporteur, comparez coût et marge sur la même période avec la même référence.

## Si l’action suivante est indisponible
Un tarif transporteur absent ne signifie pas coût nul. Le revenu exclut taxe de vente et montants collectés pour les autorités. Comparez des périodes identiques dans les exports. Corrigez factures ou affectations sources plutôt que tenter de remplacer un bénéfice calculé.

## Sur cet écran
1. Du; 2. Au; 3. Afficher.

[![Examiner le bénéfice par expédition](/help/media/operations-v2/fr-profit.png)](/help/media/operations-v2/fr-profit.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
