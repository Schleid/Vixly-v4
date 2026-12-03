---
slug: roles-and-warehouses
title: Comprendre les rôles et le périmètre d’entrepôt
summary: Un rôle décrit le travail permis chez votre entreprise.
section: team-and-company
order: 40
permissions: [ops.roles.view]
conditions: []
routes: [/staff/roles, /staff/roles/{roleId:guid}, /staff/roles/new]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/RolesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/RoleFormPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
updated: 2026-11-11
review: needs-review
---

Un rôle décrit le travail permis chez {brandName}. Son affectation détermine les succursales ou entrepôts couverts.

## Étapes
1. Ouvrez **Rôles** et examinez noms, état actif et nombre de personnes.
2. Ouvrez le rôle pour consulter son contenu lorsque le détail est proposé.
3. Comparez-le aux tâches réelles. Son nom seul ne décrit pas tout son contenu.
4. Lisez l’explication du niveau entreprise. Ces tâches ne fonctionnent pas avec un rôle limité à une succursale ou un entrepôt.
5. Sur une fiche du personnel, comparez chaque rôle et son périmètre, pas seulement son nom.
6. Distinguez Administrateur intégré et rôles personnalisés : son contenu ne se modifie pas. Utilisez les commandes proposées seulement pour le changement approuvé.

## Ce qui se passe ensuite
Modifier un rôle peut toucher tous ses titulaires. Modifier le périmètre d’une personne change son lieu de travail, sans créer un rôle.

## Exemple concret
Un rôle réception à MIA couvre cet entrepôt ; donné à l’entreprise, il peut couvrir davantage. Examinez les droits du rôle puis son affectation et périmètre chez la personne. Une tâche réservée à l’entreprise exige ce niveau même si son droit figure dans un rôle donné à l’entrepôt.

## Si l’action suivante est indisponible
Modifier un rôle partagé touche tous ses titulaires. Donner un rôle à une personne diffère d’en modifier le contenu. Administrateur intégré est fixe. Choisissez un nom métier puis inspectez les droits plutôt que vous fier au nom.

## Sur cet écran
1. Nom; 2. Voir le personnelniveau entreprise seulement.

[![Comprendre les rôles et le périmètre d’entrepôt](/help/media/operations-v2/fr-roles-and-warehouses.png)](/help/media/operations-v2/fr-roles-and-warehouses.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
