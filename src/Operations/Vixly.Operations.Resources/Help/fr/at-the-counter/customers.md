---
slug: customers
title: Retrouver un client et lire sa fiche
summary: Rechercher un client et confirmer son identité avant de consulter ses informations.
section: at-the-counter
order: 40
permissions: [ops.customers.view]
conditions: []
routes: [/staff/customers, /staff/customers/{customerId:guid}]
related: [workspace-at-a-glance, customer-accounts]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCustomerEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La liste regroupe les fiches clients auxquelles vous avez accès chez {brandName}. Confirmez l’identité avant d’utiliser une fiche : des noms proches ne désignent pas forcément la même personne. Consultez les coordonnées et informations de compte uniquement pour répondre à la demande concernée.

## Étapes
1. Ouvrez **Clients**. Saisissez nom, courriel, téléphone ou code dans **Nom, e-mail, téléphone ou code**, puis choisissez **Rechercher**.
2. Comparez nom, code et coordonnées du résultat. Ouvrez le bon client plutôt que le premier nom ressemblant.
3. Lisez son état actuel et les détails de la fiche. Consultez expéditions et colis attendus lorsque ces sections sont disponibles.
4. Utilisez une modification ou une action de compte proposée après avoir confirmé le besoin. Consulter une fiche ne signifie pas pouvoir modifier tous ses champs ou toutes ses actions.
5. Revenez à la liste ou utilisez **Effacer** pour une autre recherche.

## Et ensuite
Rechercher n’inscrit pas un nouveau client et ne modifie aucune fiche. Sans résultat, vérifiez l’orthographe et utilisez le téléphone, le courriel ou le code exact fourni. Évitez un doublon après une simple recherche de nom infructueuse. Au comptoir, utilisez la recherche de dépôt client pour poursuivre la visite physique.

## Exemple concret
Retrouvez Ana par code, téléphone ou courriel et comparez nom et contacts avant ouverture. Lisez son état et la partie expédition ou compte concernée. Un résultat de recherche ne permet pas de modifier tout le dossier : utilisez la section proposée pour correction, facture, expédition ou crédit.

## Si l’action suivante est indisponible
Ne créez pas de doublon parce qu’un filtre ou un téléphone mal saisi masque le dossier. Liste générale et recherche exacte sont distinctes. Si une action manque, suivez la tâche proposée ; n’empruntez pas un compte et ne confondez pas suspension et simple attente de vérification du courriel.

## Sur cet écran
1. Détails; 2. Colis entrants; 3. Envois.

[![Retrouver un client et lire sa fiche](/help/media/operations-v2/fr-customers.png)](/help/media/operations-v2/fr-customers.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
