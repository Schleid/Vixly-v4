---
slug: credit-settings
title: Paramètres des comptes de crédit
summary: Les paramètres définissent les choix communs lorsque votre entreprise propose du crédit.
section: setting-up
order: 160
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/credit]
related: [company-settings, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/SettingsPage.razor
updated: 2026-11-11
review: needs-review
---

Les paramètres définissent les choix communs lorsque {brandName} propose du crédit. Ils sont distincts de la limite et du solde impayé d’un client. Vérifiez les choix existants avant modification, notamment les délais de paiement et le comportement en cas de dépassement d’une limite.

## Étapes
1. Ouvrez **Paramètres du crédit** dans la navigation.
2. Lisez tout avis indiquant que le crédit est désactivé. Son activation générale se consulte dans les paramètres de l’entreprise.
3. Vérifiez **Conditions (jours)** pour le délai par défaut.
4. Dans **Quand une charge dépasse la limite**, lisez chaque règle et sélectionnez celle prévue si la modification est possible.
5. Vérifiez **Prévenir chaque mois les clients que leur relevé est prêt**.
6. Sous **Intérêts sur les montants en retard**, cochez **Facturer des intérêts sur les montants en retard** seulement si votre entreprise facture des intérêts, puis tapez le **Taux mensuel (%)** et, si vous le souhaitez, un intérêt minimum. Choisissez **Enregistrer** si le bouton est proposé puis lisez le résultat.

## Intérêts
Les intérêts sont calculés jour par jour sur ce qui est en retard, sans délai de grâce, et facturés le 1er pour le mois précédent, comme une facture à part sur le compte. Seuls les clients qui ont signé des conditions indiquant un taux paient des intérêts : changer le taux ici s'applique aux conditions signées à partir de maintenant, jamais à un compte déjà signé. Vérifiez les taux autorisés là où vous exercez.

## Et ensuite
Rouvrez la page pour confirmer les choix enregistrés. Ces règles n’accordent pas automatiquement du crédit à tous les clients et ne changent pas une limite individuelle. Consultez séparément le crédit du client concerné. Un formulaire en lecture seule permet la vérification sans modification ; l’absence de bouton d’enregistrement ne signifie pas un échec de consultation.

## Exemple concret
Choisissez délai par défaut et traitement des dépassements. Vérifiez relevés et intérêts si utilisés puis enregistrez. Comparez compte actif signé et compte en attente ou dépassé avant d’annoncer le crédit à tous.

## Si l’action suivante est indisponible
Les réglages n’ouvrent ni ne signent un compte. Défaut entreprise et conditions signées du client diffèrent. Attente de dépassement n’est pas approbation ; augmenter la limite ne règle pas l’échu.

## Sur cet écran
1. Conditions (jours); 2. La refuser; 3. Taux mensuel (%).

[![Paramètres des comptes de crédit](/help/media/operations-v2/fr-credit-settings.png)](/help/media/operations-v2/fr-credit-settings.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
