---
slug: usage-counts
title: Suivre les comptages d’utilisation
summary: Voyez combien d’employés, de clients et d’envois compte chaque entreprise, pour n’importe quelle période, et exportez les chiffres.
section: insights
order: 10
permissions: [platform.usage.view]
conditions: []
routes: [/usage]
related: [trial-emails]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Usage/UsageView.razor
  - src/Platform/Vixly.Platform.Web/Endpoints/PlatformUsageEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Hosting/OperationsUsageCountsWorker.cs
updated: 2026-12-09
review: needs-review
---

Ouvrez **Analyse**, puis **Utilisation**. La page montre, pour la période choisie, les chiffres de toutes les entreprises ensemble et une ligne par entreprise. Elle sert à suivre les essais, à voir quand une entreprise dépasse son forfait et à connaître la taille de la plateforme.

Des chiffres seulement. Le site de chaque entreprise envoie ses comptages toutes les heures : employés, invitations, employés connectés ces 30 derniers jours, agents partenaires et de soutien, clients et envois. Aucun nom, courriel ni autre détail n’arrive dans Control, et la page n’ouvre pas le dossier de l’entreprise.

## Ce que signifient les chiffres
- **Employés**, **Employés actifs** et **Clients** sont ceux de la fin de la période ; le petit chiffre à côté est la variation depuis son début.
- **Nouveaux clients** et **Envois** sont additionnés sur la période. Les envois annulés ne comptent pas.
- **Entreprises** compte les entreprises listées : en essai, actives, et celles qui ont commencé ou fini dans la période.
- Une remarque indique *Comptages manquants pour* un nombre de jours quand le site d’une entreprise était en veille ou hors ligne ; les jours manquants arrivent seuls dans les heures qui suivent. *Aucun comptage depuis* signifie que l’entreprise n’envoie plus rien.

## Étapes
1. Choisissez une période rapide comme **30 derniers jours** ou **Ce mois-ci**, ou indiquez **Du** et **Au**.
2. Affinez la liste avec **Forfait**, **Statut**, **Pays**, **Rechercher**, **En essai** ou la case de l’essai qui finit bientôt, puis sélectionnez **Appliquer**. Les totaux et le graphique suivent les filtres.
3. Choisissez un chiffre au-dessus du graphique. Les longues périodes montrent une barre par semaine ou par mois.
4. Sélectionnez le titre d’une colonne pour trier la liste.
5. Sélectionnez **Exporter en CSV** pour télécharger les chiffres et une ligne par entreprise. Chaque export est inscrit dans l’audit.

L’adresse de la page garde la période et les filtres : vous pouvez l’enregistrer ou l’envoyer à un collègue qui a le droit.

## Comptage des clients
Les clients ne sont comptés qu’une fois en vigueur les conditions qui annoncent ces comptages. D’ici là, les colonnes des clients restent vides. Une personne qui a le droit de l’activer utilise **Activer le comptage des clients** en haut de la page ; les entreprises envoient leurs chiffres de clients dans l’heure.

## E-mails sur les essais
Le personnel qui a le droit **Voir les comptages d’utilisation** peut aussi recevoir des e-mails sur les entreprises en essai ; voir *Recevoir les e-mails sur les essais*.

## Qui voit cette page
Les titulaires du droit **Voir les comptages d’utilisation** : les rôles **Administrateur**, **Technique** et **Marketing**, et tout rôle auquel l’administrateur de TechCrafters le donne. L’élément du menu est caché pour les autres. Gérer les entreprises ne donne pas accès à cette page, et cette page ne donne aucun accès au dossier des entreprises.
