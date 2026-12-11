---
slug: find-a-company
title: Trouver une entreprise
summary: Recherchez une entreprise et identifiez le bon compte.
section: companies
order: 10
permissions: [platform.tenants.view]
conditions: []
routes: [/tenants]
related: [company-page, registrations]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantList.razor
updated: 2026-11-26
review: needs-review
---

Utilisez le répertoire pour retrouver le compte Vixly d’une entreprise existante. Vérifiez son nom, son code et son état actuel avant d’ouvrir sa fiche. Des noms proches peuvent désigner des entreprises différentes.

La recherche de la barre supérieure mène également au répertoire. Une inscription qui n’a pas encore créé de fiche figure dans la liste des inscriptions. Une recherche vide ne prouve donc pas qu’aucune inscription n’a commencé.

## Étapes
1. Ouvrez **Locataires** dans la navigation.
2. Renseignez **Rechercher nom, code, adresse, e-mail ou téléphone** avec le nom ou le code. Utilisez une partie distinctive du nom si son orthographe complète est incertaine.
3. Précisez **Statut** ou **Étiquette** si vous connaissez ces informations. Choisissez **Appliquer** pour appliquer les filtres.
4. Ouvrez le nom correspondant. Confirmez l’identité de l’entreprise sur sa fiche avant de poursuivre une tâche de soutien ou de facturation.

Le statut montre où en est l’entreprise : d’abord son compte (**Suspendu**, **Désactivé**, **Banni**), puis son abonnement (**Essai**, **Paiement en attente**, **En retard de paiement**, **Bloqué pour non-paiement**, **Abonnement terminé**). **Actif** veut dire que le compte est ouvert et l’abonnement à jour. Filtrez sur **Bloqué pour non-paiement** pour trouver les entreprises qui doivent payer avant de pouvoir travailler de nouveau.

## Et ensuite
La fiche rassemble le profil et les rubriques accessibles à votre compte. Une recherche ou une consultation ne modifie aucune donnée. Si aucun résultat ne convient, vérifiez les filtres et les inscriptions avant de recommencer une inscription.