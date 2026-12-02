---
slug: book-a-door-pickup
title: Réserver un ramassage à domicile
summary: Demandez à l’entreprise de ramasser vos marchandises à votre adresse à l’une de ses dates de ramassage.
section: shipping
order: 40
permissions: []
conditions: [door_pickup]
routes: [/customer/pickups]
related: [create-a-shipment]
sources:
  - src/Customer/Vixly.Customer.Web/Components/Portal/PickupFormPage.razor
  - src/Customer/Vixly.Customer.Web/Components/Portal/PickupsPage.razor
  - src/Customer/Vixly.Customer.Web/Portal/CustomerPickupEndpoints.cs
updated: 2026-12-02
review: ok
---

{brandName} peut ramasser vos marchandises à votre adresse certains jours. Vous réservez le ramassage pour l’un de vos envois, et le prix est affiché avant la réservation.

## Étapes
1. Ouvrez **Ramassages** et choisissez **Demander un ramassage**.
2. Vérifiez le **Code postal** de l’adresse où se trouvent les marchandises et choisissez **Voir les dates de ramassage**. Vous voyez les heures de ramassage, le prix et la date limite de réservation de votre zone.
3. Choisissez une **Date de ramassage**. Une date marquée **Complet** ne peut pas être réservée.
4. Indiquez **Marchandises prêtes à partir de**, choisissez l’**Envoi** concerné, puis vérifiez l’adresse et le **Téléphone le jour du ramassage**.
5. Si le formulaire propose **Colis par type (facultatif)**, vous pouvez indiquer combien de chaque type. Indiquez le nombre de **Colis** et **Ce que nous ramassons**, puis choisissez **Réserver le ramassage**.

## Ce qui se passe ensuite
Vous recevez un courriel avec le numéro du ramassage, la date, les heures et l’adresse. Ayez les marchandises prêtes et quelqu’un à l’adresse. Vos ramassages apparaissent sur la page **Ramassages** ; vous pouvez en annuler un avec **Annuler le ramassage** jusqu’à sa date limite de réservation.

Après le ramassage, la liste l’indique comme ramassé ou manqué. Le prix du ramassage est ajouté à la facture de votre envoi, avec des frais de ramassage manqué quand les marchandises n’étaient pas prêtes ou qu’il n’y avait personne.

## Exemple
Votre entreprise ramasse le mardi, accepte les réservations jusqu’à la veille à 17 h et facture 15,00 par ramassage, gratuit à partir de 3 colis. Vous réservez mardi pour 3 cartons le dimanche soir : le ramassage est gratuit.

## Si l’action suivante n’est pas disponible
Si aucune zone ne dessert votre code postal, déposez vos marchandises dans l’un des entrepôts de l’entreprise. Si aucun envoi n’est proposé, créez d’abord l’envoi. Après la date limite de réservation, contactez l’entreprise pour modifier un ramassage.

[![Réserver un ramassage à domicile](/customer/help/media/v2/fr-pickup.png)](/customer/help/media/v2/fr-pickup.png)

Exemple fictif. Utilisez l’adresse et les informations de votre propre compte. Sélectionnez l’image pour l’agrandir.
