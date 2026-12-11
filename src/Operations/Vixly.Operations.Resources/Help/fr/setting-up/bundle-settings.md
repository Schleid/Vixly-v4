---
slug: bundle-settings
title: Paramètres des regroupements
summary: Les paramètres définissent les choix utilisés par votre entreprise pour préparer le fret regroupé.
section: setting-up
order: 170
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/bundles]
related: [company-settings, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/BundleSettingsPage.razor
updated: 2026-10-25
review: needs-review
---

Les paramètres définissent les choix utilisés par {brandName} pour préparer le fret regroupé. Vérifiez noms et méthode avec l’équipe de préparation et d’expédition. Ce sont des choix communs à l’entreprise, pas un ordre de charger une expédition ou fermer un regroupement existant.

## Étapes
1. Ouvrez **Paramètres des groupages** et examinez le formulaire avant modification.
2. Vérifiez **Types de groupage**. Faites correspondre les entrées aux contenants utilisés et suivez le format indiqué dans le champ.
3. Dans **Quand un groupage atteint son objectif**, lisez les règles de destination puis sélectionnez celle prévue si la modification est possible.
4. Dans **Envois consolidés**, lisez les méthodes et leurs indications avant de choisir celle de l’entreprise.
5. Choisissez **Enregistrer** si disponible et vérifiez le résultat avant de quitter la page.

## Et ensuite
Rouvrez la page pour confirmer les valeurs. Modifier ces paramètres ne place pas de colis dans un regroupement, ne les réemballe pas et ne les expédie pas. Ces étapes s’effectuent dans leurs écrans de travail. Si le formulaire est en lecture seule, consultez les choix actuels sans attendre l’enregistrement d’une modification.

## Exemple concret
Définissez les types avec les mots des unités physiques et choisissez le traitement de l’objectif atteint. Vérifiez regroupement ou reconditionnement des expéditions consolidées. Enregistrez avant le prochain lot et examinez ses choix.

## Si l’action suivante est indisponible
L’objectif n’est pas le poids brut réel. Les réglages ne rouvrent pas un lot et ne déplacent pas de colis. Supprimer tous les types signifie absence de type pour les nouveaux, pas disparition des unités emballées.

## Sur cet écran
1. Types de groupage; 2. Avertir et accepter le colis; 3. Refuser le colis.

[![Paramètres des regroupements](/help/media/operations-v2/fr-bundle-settings.png)](/help/media/operations-v2/fr-bundle-settings.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
