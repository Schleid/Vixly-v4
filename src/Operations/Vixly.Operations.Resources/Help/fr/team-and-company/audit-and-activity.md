---
slug: audit-and-activity
title: Examiner l’historique et les connexions
summary: L’historique suit les changements de votre entreprise ; l’activité suit les sessions des comptes.
section: team-and-company
order: 90
permissions: [ops.audit.view]
conditions: []
routes: [/staff/audit, /staff/activity]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/AuditPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/ActivityPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsSettingsEndpoints.cs
updated: 2026-11-11
review: needs-review
---

L’historique suit les changements de {brandName} ; l’activité suit les sessions des comptes. Choisissez la vue adaptée à votre recherche.

## Étapes
1. Ouvrez **Historique** pour un changement métier.
2. Choisissez personne, domaine et dates puis **Rechercher**.
3. Lisez date, auteur, changement et détails. Parcourez les pages anciennes ou récentes si nécessaire.
4. Ouvrez **Activité de connexion** pour les connexions plutôt que les changements métier.
5. Filtrez le membre puis comparez appareil, navigateur, pays, connexion et déconnexion.
6. Gardez la référence pour le suivi. Une entrée prouve une action enregistrée, sans demander de la répéter ou l’annuler.

## Ce qui se passe ensuite
Ces vues sont en lecture seule. Examinez l’activité inattendue par le parcours habituel de gestion des comptes ; le navigateur seul ne prouve pas l’identité d’une personne.

## Exemple concret
Pour un changement contesté, filtrez historique par domaine, personne et dates puis lisez les détails. Pour une connexion, utilisez l’activité du membre concerné. Gardez heure et référence exactes pour permettre à un collègue d’examiner le même événement.

## Si l’action suivante est indisponible
Navigateur ou pays ne prouvent pas qui utilisait physiquement le compte. Historique métier et sessions répondent à des questions distinctes. Ces vues n’annulent pas et ne changent pas la sécurité : établissez les faits avant une correction séparée.

## Sur cet écran
1. Domaine; 2. Du; 3. Au.

[![Examiner l’historique et les connexions](/help/media/operations-v2/fr-audit-and-activity.png)](/help/media/operations-v2/fr-audit-and-activity.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
