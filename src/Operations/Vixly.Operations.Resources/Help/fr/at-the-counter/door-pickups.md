---
slug: door-pickups
title: Ramassages à domicile
summary: Voir, réserver, déplacer et annuler les ramassages chez les expéditeurs.
section: at-the-counter
order: 95
permissions: [ops.door_pickups.manage]
conditions: []
routes: [/staff/pickups/, /staff/pickups/new]
related: [door-pickup, shipments-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupFormPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDoorPickupDeskEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Components/Delivery/PickupStopItem.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveriesPage.razor
updated: 2026-12-02
review: ok
---

{brandName} ramasse les marchandises à l’adresse de l’expéditeur dans ses zones de ramassage. Les clients réservent depuis leur compte ; vous pouvez aussi réserver pour eux, par exemple au téléphone. Cette page liste chaque ramassage par date pour que l’équipe sache où aller.

## Étapes
1. Ouvrez **Ramassages à domicile**. La liste montre les deux prochaines semaines. Modifiez **Du** et **Au**, choisissez une zone si vous en avez plusieurs, puis choisissez **Afficher**.
2. Chaque ligne donne le numéro du ramassage, la date et les heures, le client et l’envoi, l’adresse et le téléphone du jour, les marchandises et le **Prix** fixé à la réservation.
3. Pour réserver pour un client, choisissez **Réserver un ramassage pour un client**. Saisissez le **Numéro ou courriel du client** et, si les marchandises ne sont pas à son adresse, le **Code postal du ramassage**, puis choisissez **Rechercher**.
4. Choisissez la **Date de ramassage**, l’heure sous **Marchandises prêtes à partir de**, l’**Envoi** concerné, l’adresse, le **Téléphone le jour du ramassage**, le nombre de **Colis** et **Ce que nous ramassons**. Choisissez **Réserver le ramassage**.
5. Pour changer la date d’un ramassage demandé, saisissez la **Nouvelle date** et choisissez **Déplacer**. Pour l’annuler, saisissez le **Motif** et choisissez **Annuler le ramassage**.

## Ce qui se passe ensuite
Le client reçoit un courriel quand un ramassage est réservé, déplacé ou annulé, avec un lien vers ses ramassages. Une date qui a atteint sa limite de ramassages par jour apparaît **Complet**. Le personnel peut déplacer ou annuler un ramassage après la date limite ; le client ne le peut pas et doit vous contacter.

## En tournée et au retour à l’entrepôt
1. Dans **Livraison à domicile**, la liste **Ramassages à domicile sans tournée** montre les ramassages qui ne sont pas encore sur une tournée. Cochez-les en planifiant une tournée de la même date ; une tournée peut ne porter que des ramassages, ou des ramassages et des livraisons.
2. En tournée, le chauffeur enregistre chaque ramassage avec **Enregistrer comme ramassé** (qui a remis les marchandises et les colis pris) ou **Enregistrer comme manqué** (pourquoi). Quand le chauffeur encaisse à la porte, le formulaire montre le montant ; cochez **Non payé à la porte** si le client ne peut pas payer. La feuille de route liste aussi les ramassages.
3. Au retour du chauffeur, affichez **À recevoir**, choisissez **Recevoir** pour chaque ramassage, puis **Ajouter les colis au comptoir** pour les mettre dans l’envoi.
4. Le prix du ramassage, pour les colis pris, et les frais de ramassage manqué quand les marchandises n’étaient pas prêtes ou qu’il n’y avait personne, vont sur la facture de l’envoi. L’envoi attend ses ramassages avant d’être définitif.

## Exemple
Un client appelle le lundi à 18 h, après la limite pour mardi. Vous réservez le ramassage pour jeudi, la prochaine date ouverte, pour 2 colis d’effets personnels. Le prix suit la zone : 15,00 par ramassage.

## Si l’action suivante n’est pas disponible
*Aucune zone de ramassage ne couvre cette adresse* signifie que le code postal est hors de toute zone en service ; vérifiez les zones dans Paramètres → Ramassage à domicile. Si le client n’a aucun envoi partant de l’entrepôt de la zone, créez d’abord l’envoi. Cette page demande le droit de réserver les ramassages à domicile et n’apparaît que si votre forfait comprend le ramassage à domicile.

[![Ramassages à domicile](/help/media/operations-v2/fr-door-pickups.png)](/help/media/operations-v2/fr-door-pickups.png)

Exemple fictif sur les vraies commandes de l’application. Les options dépendent de l’enregistrement et de vos accès. Sélectionnez l’image pour l’agrandir.
