---
slug: branches-and-warehouses
title: Succursales et entrepôts
summary: Les succursales et entrepôts représentent les lieux de travail de votre entreprise.
section: setting-up
order: 30
permissions: [ops.branches.view, ops.warehouses.view]
conditions: []
routes: [/staff/locations, /staff/locations/branch/{branchId:guid?}, /staff/locations/warehouse/{warehouseId:guid?}]
related: [customers-mailbox, storage-locations, printers]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/LocationsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/BranchFormPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/WarehouseFormPage.razor
updated: 2026-11-19
review: needs-review
---

Les succursales et entrepôts décrivent où {brandName} travaille. Une succursale est un pays ou un marché que vous desservez, par exemple États-Unis ou Haïti. Ses entrepôts sont les lieux réels sur place : boîte postale, réception, stockage, points de retrait. Une succursale n'est ni « origine » ni « destination » : vos routes et les rôles de chaque entrepôt décident de ce qui va où.

## Étapes
1. Ouvrez **Adresses et contacts** et vérifiez les listes de succursales et d'entrepôts qui vous sont accessibles.
2. Pour ajouter un pays desservi, choisissez **Ajouter une agence** : indiquez un code et un nom, choisissez son pays et, si le pays l'exige, son identité légale sur place (raison sociale, numéro fiscal, mentions imprimées sur les factures).
3. Laissez **Bureau principal (facultatif)** vide si la succursale n'a pas de bureau propre. Seule une succursale avec bureau peut apparaître sur votre site.
4. Pour ajouter un lieu, choisissez **Ajouter un entrepôt**, choisissez sa succursale, puis saisissez son code, son nom et son adresse. L'adresse doit se trouver dans le pays de la succursale.
5. Sélectionnez les rôles réels de l'entrepôt et vérifiez le choix de visibilité sur le site. Choisissez **Enregistrer** lorsque la modification est possible.
6. Pour une ville desservie par un hub, choisissez ce hub dans **Desservi via**. Seul un hub desservi via personne est proposé, et un hub reste sur **Aucun hub (direct)** : le champ est grisé tant que **Hub (porte d’entrée)** est coché. La zone du hub comprend le hub et chaque entrepôt desservi via lui.

## Numéros par pays
Sous **Contacts par pays**, choisissez **Ajouter un contact**, le pays, puis saisissez chaque numéro qui joint votre centre d’appels là-bas, un par ligne, et WhatsApp si vous l’utilisez. Votre site les affiche sur sa page *Contact* (pour le pays du visiteur) et sur sa page des adresses, pays de A à Z. L’email et les horaires que voient vos clients se règlent une seule fois pour toute l’entreprise, dans **Site web** sous **Contact général**.

## Et ensuite
Les factures émises dans un entrepôt impriment l'identité légale de sa succursale si elle est renseignée, sinon celle de l'entreprise. Créer un entrepôt ne configure pas les étagères, les imprimantes ni les prix ; configurez-les séparément. La visibilité sur le site et l'activité sont deux choix distincts ; vérifiez les deux avant de donner une adresse aux clients.

## Exemple concret
Créez la succursale puis son entrepôt avec adresse, pays et rôles corrects. La réception accueille les cartons transporteur ; le point de retrait sert les destinataires. Pour une destination desservie par plateforme, choisissez la plateforme réelle sans remplacer l’adresse finale. Vérifiez l’arbre obtenu.

## Si l’action suivante est indisponible
Le nom ne rend pas un entrepôt admissible à réception ou retrait. Vérifiez rôles, activité et services. Succursale et pays incorrects affectent trajet et visibilité ; corrigez avant de nouveaux envois.

## Sur cet écran
1. Agences; 2. Entrepôts; 3. Contacts par pays.

[![Succursales et entrepôts](/help/media/operations-v2/fr-branches-and-warehouses.png)](/help/media/operations-v2/fr-branches-and-warehouses.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
