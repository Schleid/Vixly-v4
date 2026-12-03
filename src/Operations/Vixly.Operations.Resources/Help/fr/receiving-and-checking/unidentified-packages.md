---
slug: unidentified-packages
title: Identifier un colis non annoncé
summary: Lire l’étiquette physique et vérifier le propriétaire avant d’affecter un carton reçu.
section: receiving-and-checking
order: 30
permissions: [ops.parcels.assign]
conditions: []
routes: [/staff/parcels/unidentified]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/UndeclaredLabelPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsParcelEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un colis non identifié est arrivé chez {brandName} sans renseignements suffisants pour retrouver son propriétaire. Sa présence à l’entrepôt ne prouve pas qui peut le réclamer. Utilisez l’étiquette et les choix de vérification de la fiche ; un nom proche ou une fin de suivi semblable ne suffit pas pour attribuer le colis.

## Étapes
1. Ouvrez la vue des colis non identifiés et recherchez le carton avec son identifiant d’entrepôt ou son suivi.
2. Ouvrez sa fiche. Comparez carton, étiquette, entrepôt et emplacement avant toute saisie.
3. Enregistrez le nom, le code client et l’expéditeur visibles sur l’étiquette dans le formulaire correspondant. Enregistrez uniquement les renseignements réellement présents.
4. Dans **Attribuer à un client**, saisissez le code du client vérifié. Lisez **Le client a donné** et choisissez la preuve réellement fournie.
5. Vérifiez encore client et colis, puis choisissez **Attribuer le colis**.

## Et ensuite
Relisez le propriétaire, l’affectation à une expédition et les blocages restants. L’affectation ne remplace pas la déclaration du contenu ni les instructions du client. Si la preuve est insuffisante, gardez le colis non identifié et suivez la procédure de recherche plutôt que de deviner un propriétaire.

## Exemple concret
L’étiquette indique C00001 mais aucun suivi n’a été annoncé. Ouvrez le colis physique, recopiez nom, code de boîte et expéditeur depuis l’étiquette, puis enregistrez. Avant attribution, vérifiez la demande du client avec une preuve proposée, par exemple le suivi transporteur. Saisissez le code client vérifié et la preuve fournie. Attribuer change le propriétaire ; enregistrer l’étiquette ne le change pas.

## Si l’action suivante est indisponible
N’attribuez pas sur un nom ressemblant ou le suivi d’un autre client. Sans preuve, gardez le colis non identifié dans sa zone dédiée. Recherchez le colis déjà reçu avant toute création ; une annonce tardive ne justifie pas de recevoir le même carton deux fois.

## Sur cet écran
1. Code client; 2. Le numéro de suivi du transporteur; 3. Attribuer le colis.

[![Identifier un colis non annoncé](/help/media/operations-v2/fr-unidentified-packages.png)](/help/media/operations-v2/fr-unidentified-packages.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
