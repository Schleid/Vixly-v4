---
slug: invite-staff
title: Inviter un membre du personnel
summary: Invitez chaque personne à utiliser son propre compte chez votre entreprise.
section: team-and-company
order: 10
permissions: [ops.staff.invite]
conditions: []
routes: [/staff/people]
related: [roles-and-warehouses, first-sign-in]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Invitez chaque personne à utiliser son propre compte chez {brandName}. Choisissez rôle et périmètre avant l’envoi.

## Étapes
1. Ouvrez **Personnel** et dépliez **Inviter une personne** si le formulaire est proposé.
2. Saisissez **Nom complet**, **E-mail** et **Langue des e-mails**. Vérifiez l’adresse avec la personne.
3. Choisissez volontairement **Rôle** ; aucun rôle n’est présélectionné. Vérifiez son contenu.
4. Choisissez **Où** : entreprise, succursale ou entrepôt. Un rôle limité à un entrepôt n’active pas le travail réservé à l’entreprise.
5. Vérifiez personne et périmètre puis **Envoyer l’invitation**. La personne configure elle-même son compte.
6. Si le renvoi est proposé sur la fiche invitée, corrigez l’adresse et utilisez **Renvoyer l’invitation**. Le nouveau lien remplace l’ancien.

## Ce qui se passe ensuite
L’invitation ne prouve pas la fin de configuration. Vérifiez l’état avant d’attribuer du travail et ne transférez jamais l’invitation à une autre personne.

## Exemple concret
Invitez un agent avec son courriel vérifié, sa langue, le rôle voulu et son entrepôt. Vérifiez le périmètre avant envoi : entreprise entière dépasse un seul entrepôt. La personne suit sa propre invitation et configure son compte ; vérifiez ensuite état et rôles sur sa fiche.

## Si l’action suivante est indisponible
Aucun rôle n’est choisi d’avance. Adresse erronée ou lien expiré : utilisez le renvoi proposé sur l’invité plutôt que créer un doublon. Le nouveau lien remplace l’ancien. N’attribuez pas Administrateur pour un menu absent ; vérifiez rôle et périmètre.

## Sur cet écran
1. Rechercher; 2. Inviter une personne +; 3. Nom complet.

[![Inviter un membre du personnel](/help/media/operations-v2/fr-invite-staff.png)](/help/media/operations-v2/fr-invite-staff.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
