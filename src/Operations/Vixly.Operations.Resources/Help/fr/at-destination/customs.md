---
slug: customs
title: Enregistrer une mise à jour douanière
summary: Enregistrez les décisions douanières réellement applicables au chargement de votre entreprise.
section: at-destination
order: 20
permissions: [ops.customs.record]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Arrivals/GetOperationsArrival/GetOperationsArrivalUseCase.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Enregistrez les décisions douanières réellement applicables au chargement de {brandName}. L’arrivée à l’entrepôt ne constitue pas un dédouanement.

## Étapes
1. Ouvrez l’arrivée du départ et de l’entrepôt concernés.
2. Repérez **Douane** lorsque l’entrepôt assure ces opérations.
3. Choisissez soigneusement **Pour** : départ entier ou objet proposé. Vérifiez le numéro avant une mise à jour générale.
4. Choisissez l’étape réelle dans **Étape**.
5. Pour une retenue, indiquez **Message pour le client (retenu seulement)** avec une explication claire et adaptée au client.
6. Choisissez **Enregistrer** et vérifiez les dossiers concernés. Ne déclarez pas un dédouanement supposé ou seulement prévu.

## Ce qui se passe ensuite
Les colis retenus ne peuvent pas être remis ni réexpédiés avant leur dédouanement. Celui-ci ne règle pas les frais et ne supprime pas les autres conditions.

## Exemple concret
La décision concerne un lot reçu encore présent. Ouvrez l’arrivée, choisissez ce lot et l’étape douanière réelle. Pour une retenue, saisissez l’explication destinée au client. Choisissez tout le départ seulement si la décision réelle couvre ce chargement, pas pour gagner du temps sur la vérification.

## Si l’action suivante est indisponible
La mise à jour concerne ce qui est reçu et encore ici, pas l’absent ou le déjà réexpédié. Une retenue interdit retrait et réexpédition jusqu’à libération. Dédouaner ne paie pas les frais et ne supprime pas un autre blocage. Enregistrer ne demande pas aux autorités d’effectuer l’étape.

## Sur cet écran
1. Étape En douane Dédouané Retenu; 2. Pour Toute l’expédition; 3. Message pour le client (retenu seulement).

[![Enregistrer une mise à jour douanière](/help/media/operations-v2/fr-customs.png)](/help/media/operations-v2/fr-customs.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
