---
slug: manage-a-staff-account
title: Gérer l’état d’un compte du personnel
summary: Ces commandes modifient l’accès d’une autre personne à votre entreprise.
section: team-and-company
order: 30
permissions: [ops.staff.lock, ops.staff.suspend, ops.staff.reactivate, ops.staff.deactivate, ops.staff.reset_second_factor, ops.staff.end_sessions]
conditions: []
routes: [/staff/people/{userId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Ces commandes modifient l’accès d’une autre personne à {brandName}. Vérifiez identité et motif avant changement ou déconnexion.

## Étapes
1. Retrouvez la personne dans **Personnel** puis ouvrez sa fiche. Comparez nom, courriel, état et rôles.
2. Examinez **Compte et sécurité**. Seules les opérations disponibles sont proposées ; votre compte et le propriétaire ont des restrictions supplémentaires.
3. Si proposé, choisissez l’état dans **Changer le statut**, indiquez **Motif** puis soumettez.
4. Utilisez **Déconnecter partout** seulement pour terminer les connexions actuelles ; cela ne remplace pas le choix du bon état.
5. Utilisez **Réinitialiser l’application d’authentification** seulement pour une récupération vérifiée. La personne configure ensuite son propre authentificateur.
6. Lisez le résultat et rouvrez la fiche pour vérifier l’état avant d’annoncer la fin du changement.

## Ce qui se passe ensuite
Déconnexion, changement d’état et réinitialisation ont des effets distincts. Ne réinitialisez pas l’authentification pour résoudre un menu absent.

## Exemple concret
Pour interrompre temporairement le travail, ouvrez la bonne fiche et choisissez l’état proposé adapté avec un motif factuel. Pour terminer les connexions, utilisez l’action de sessions. Pour un authentificateur perdu, vérifiez la demande puis réinitialisez si proposé ; la personne configure elle-même son remplacement.

## Si l’action suivante est indisponible
État, sessions et authentificateur sont distincts. Une réinitialisation ne crée pas d’affectation d’entrepôt ; une déconnexion ne remplace pas la décision d’état. Vérifiez personne et résultat. Propriétaire et compte personnel ont des restrictions supplémentaires, sans contournement par un autre compte.

## Sur cet écran
1. Changer le statut; 2. Motif; 3. Changer le statut.

[![Gérer l’état d’un compte du personnel](/help/media/operations-v2/fr-manage-a-staff-account.png)](/help/media/operations-v2/fr-manage-a-staff-account.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
