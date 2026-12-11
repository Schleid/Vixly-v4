---
slug: trial-emails
title: Recevoir les e-mails sur les essais
summary: Choisissez le résumé hebdomadaire et les alertes sur les entreprises en essai, et réglez quand ils partent.
section: insights
order: 20
permissions: [platform.usage.view]
conditions: []
routes: [/usage/settings]
related: [usage-counts]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Account/MyUsageAlerts.razor
  - src/Platform/Vixly.Platform.Web/Features/Usage/UsageAlertSettingsPanel.razor
  - src/Platform/Vixly.Platform.Web/Components/Pages/TrialEmailsSettingsPage.razor
  - src/Platform/Vixly.Platform.Application/Usage/PlatformUsageAlertClock.cs
updated: 2026-12-10
review: needs-review
---

Le personnel qui a le droit **Voir les comptages d’utilisation** peut choisir de recevoir des e-mails sur les entreprises en essai. Ouvrez **Mon compte** et sélectionnez **Recevoir les e-mails sur les essais** ; sélectionnez **Arrêter les e-mails sur les essais** pour les arrêter. Personne ne les reçoit sans l’avoir choisi.

- Un résumé hebdomadaire le lundi matin liste chaque entreprise en essai avec ses chiffres des 7 derniers jours ; celles à suivre viennent en premier.
- **Essai qui se refroidit** : aucun membre du personnel de l’entreprise ne s’est connecté depuis un nombre de jours.
- **Essai qui finit bientôt** : un nombre de jours avant la fin de l’essai, en disant si une carte est enregistrée pour le prélèvement automatique.
- **Essai qui décolle** : l’entreprise a fait son premier envoi, ou a atteint un nombre de clients.

Chaque e-mail part une seule fois par entreprise et par essai, ne contient que des chiffres et renvoie vers la page Utilisation filtrée sur l’entreprise. Une personne qui a le droit d’activer le comptage des clients règle les e-mails dans les paramètres, **E-mails sur les essais** : chacun peut être désactivé, les nombres de jours et de clients changés, l’heure et le fuseau du résumé choisis ; sélectionnez ensuite **Enregistrer les e-mails sur les essais**.

## Qui les reçoit
Les titulaires du droit **Voir les comptages d’utilisation** qui les ont choisis. Les réglages sont modifiés par ceux qui peuvent activer le comptage des clients.
