---
slug: counter-drop-off
title: Recevoir un dépôt client au comptoir
summary: Retrouver le client, choisir l’expédition et saisir les cartons apportés.
section: at-the-counter
order: 10
permissions: [ops.counter.serve]
conditions: []
routes: [/staff/counter/, /staff/counter/customers/{customerId:guid}, /staff/counter/shipments/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterCustomerPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCounterEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Le dépôt client concerne les marchandises apportées directement à {brandName}. Il diffère d’une livraison de transporteur à la réception de l’entrepôt. Retrouvez d’abord le client, puis gardez ensemble son expédition et ses cartons pendant toute la visite.

## Étapes
1. Ouvrez **Dépôt client**. Saisissez téléphone, courriel ou code et choisissez **Chercher**. Confirmez le client avant de continuer.
2. Consultez ses expéditions. Ouvrez celle concernée ou complétez le formulaire proposé avec origine, destination finale, destinataire, service et nombre de colis. Lisez les conditions de l’assurance choisie.
3. Pour chaque carton physique, saisissez ses mesures réelles et les marchandises et valeurs déclarées par le client. Respectez unités et devise affichées. Ajoutez le carton une seule fois et vérifiez son étiquette.
4. Comparez nombre saisi et nombre attendu. Corrigez les erreurs avant le dernier colis ; atteindre le nombre prévu finalise l’expédition et son montant.
5. Relisez l’expédition et passez à l’étape de paiement proposée pour ce client.
6. Choisissez **Effacer · client suivant** avant de recevoir le client suivant.

## Et ensuite
Finaliser l’expédition ne prouve ni un paiement ni un départ. Lisez le résultat et suivez les instructions de caisse. N’utilisez pas le formulaire du client précédent pour les cartons de la personne suivante.

## Exemple concret
Ana apporte deux cartons pour Marc à Port-au-Prince. Retrouvez Ana, vérifiez sa situation, puis choisissez origine, point de retrait ou adresse de livraison, nom et téléphone du destinataire, service et nombre de deux colis. Ouvrez l’expédition et saisissez chaque carton séparément. Pour plusieurs marchandises, dépliez les articles supplémentaires et indiquez description, quantité, valeur unitaire et état neuf/usagé. Deux chemises à 15 chacune donnent quantité 2 et valeur unitaire 15, pas 30 chacune. Faites recueillir la déclaration/signature avant le dernier carton.

## Si l’action suivante est indisponible
Le dernier colis attendu finalise l’expédition : ajoutez fournitures, vérifiez assurance et corrigez mesures ou nombre prévu avant sa saisie. Un client suspendu ou en situation non conforme ne peut pas commencer un autre envoi ou colis. Finaliser n’encaisse pas : vérifiez la facture puis passez en caisse. Vérifiez les étiquettes avant le client suivant.

## Sur cet écran
1. Destination Port-au-Prince pickup point · Port-au-Prince; 2. Service Aérien standard; 3. Nombre de colis.

[![Recevoir un dépôt client au comptoir](/help/media/operations-v2/fr-counter-drop-off.png)](/help/media/operations-v2/fr-counter-drop-off.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.

## Sur cet écran — 2
1. Poids (lb); 2. Contenu; 3. Valeur (USD).

[![Recevoir un dépôt client au comptoir](/help/media/operations-v2/fr-counter-drop-off-parcels.png)](/help/media/operations-v2/fr-counter-drop-off-parcels.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
