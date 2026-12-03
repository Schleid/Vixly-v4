---
slug: invite-a-partner-agent
title: Inviter un agent partenaire à destination
summary: Un agent travaille dans un entrepôt partenaire pour votre entreprise.
section: team-and-company
order: 20
permissions: [ops.staff.invite]
conditions: [partner_agents]
routes: []
related: [partner-agents-at-a-glance, branches-and-warehouses]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffListPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
updated: 2026-11-11
review: needs-review
---

Un agent travaille dans un entrepôt partenaire pour {brandName}. Utilisez l’invitation partenaire plutôt qu’une invitation ordinaire pour toute l’entreprise.

## Étapes
1. Ouvrez **Personnel** puis **Inviter un agent partenaire** lorsque des entrepôts partenaires sont proposés.
2. Saisissez nom, courriel et langue. Vérifiez l’identité de la personne qui utilisera le compte.
3. Choisissez **Entrepôt du partenaire** et comparez-le au travail réel à destination.
4. Lisez l’explication du travail partenaire avant **Envoyer l’invitation**.
5. La personne configure elle-même son compte et vérifie l’entrepôt à sa connexion.
6. Si aucun entrepôt partenaire n’apparaît, vérifiez sa configuration par le parcours habituel plutôt que choisir un autre entrepôt.

## Ce qui se passe ensuite
Le travail est limité à l’entrepôt affecté. L’encaissement dépend aussi du réglage de l’entreprise. Les autres clients, tarifs et tâches d’administration du personnel ne sont pas ouverts.

## Exemple concret
Pour un point partenaire, utilisez l’invitation partenaire et choisissez cet entrepôt précis. Vérifiez nom, courriel et langue. Après configuration, le travail correspond aux arrivées, douane, retrait ou livraison accordés dans cet entrepôt.

## Si l’action suivante est indisponible
Une invitation ordinaire pour toute l’entreprise ne remplace pas celle du partenaire. Sans choix d’entrepôt, vérifiez opérateur et configuration partenaire. L’encaissement est distinct et apparaît seulement si l’entreprise l’autorise à cet endroit.

## Sur cet écran
1. Rechercher; 2. Inviter une personne +; 3. Nom complet.

[![Inviter un agent partenaire à destination](/help/media/operations-v2/fr-invite-a-partner-agent.png)](/help/media/operations-v2/fr-invite-a-partner-agent.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
