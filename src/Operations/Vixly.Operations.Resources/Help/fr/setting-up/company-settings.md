---
slug: company-settings
title: Paramètres de l’entreprise
summary: Les paramètres définissent comment votre entreprise enregistre les montants, les mesures et le travail quotidien.
section: setting-up
order: 20
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings]
related: [invoice-settings, payment-settings, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/SettingsPage.razor
updated: 2026-11-04
review: needs-review
---

Les paramètres définissent comment {brandName} enregistre les montants, les mesures et le travail quotidien. Ces choix concernent plusieurs écrans : vérifiez les valeurs actuelles avant toute modification. Certains lecteurs peuvent consulter sans modifier ; utilisez les champs et le bouton d’enregistrement effectivement disponibles.

## Étapes
1. Dans la partie Paramètres du menu, ouvrez **Paramètres généraux**.
2. Consultez **Devise de facturation**. Lisez l’avis associé : la devise est verrouillée dès que des factures existent.
3. Vérifiez **Poids**, **Dimensions** et **Fuseau horaire** selon les pratiques de l’entreprise.
4. Examinez les choix de paiement à destination, crédit, prix publics et livraison. Lisez les exigences de connexion avant de les modifier.
5. Vérifiez les préfixes dans **Numérotation**. Si la page permet la modification, choisissez **Enregistrer**.

## Et ensuite
Lisez le résultat puis rouvrez la page pour confirmer les choix enregistrés. Un paramètre enregistré ne crée pas de facture, ne réceptionne pas de colis et ne configure pas un prestataire de paiement. Utilisez les pages de facturation et de paiement pour leurs règles détaillées.

## Exemple concret
Choisissez la devise avant la première facture : ensuite elle ne se modifie plus ici. Choisissez les unités réellement utilisées et le fuseau des dates métier. Vérifiez séparément retrait, domicile, crédit et port dû, puis enregistrez et rouvrez.

## Si l’action suivante est indisponible
Changer d’unité ne remesure pas un carton. Le port dû permet le transport avant paiement, pas la gratuité. Si la devise est verrouillée, une nouvelle facture ou un préfixe différent ne la déverrouille pas.

## Sur cet écran
1. Devise de facturation AED AFN ALL AMD ANG AOA ARS AUD AWG AZN BAM BBD BDT BGN BHD BIF BMD BND BOB BRL BSD BTN ; 2. Poids Kilogrammes (kg) Livres (lb); 3. Fuseau horaire.

[![Paramètres de l’entreprise](/help/media/operations-v2/fr-company-settings.png)](/help/media/operations-v2/fr-company-settings.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
