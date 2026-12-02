---
slug: door-pickup
title: Zones et calendrier de ramassage
summary: Définissez où votre entreprise ramasse les marchandises chez l’expéditeur, quels jours et à quel prix.
section: setting-up
order: 205
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/door-pickup]
related: [delivery-settings, pickup-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/CollectionAreaPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Site/SitePickupPage.razor
updated: 2026-12-02
review: needs-review
---

{brandName} peut ramasser les marchandises chez l’expéditeur. Vous choisissez où, quels jours et à quel prix, et le site de l’entreprise affiche un **Calendrier de ramassage** pour que les clients voient les prochaines dates de leur code postal. Le ramassage à domicile fait partie de certaines offres seulement ; sans lui, cette page n’apparaît pas.

## Étapes
1. Ouvrez **Ramassage à domicile**. Cochez **Proposer le ramassage à domicile**. Cochez **Le chauffeur encaisse le prix du ramassage à la porte** si vos chauffeurs encaissent le prix en espèces ; sinon il va sur la facture de l’envoi. Choisissez **Enregistrer**. Tant qu’aucune zone n’est en service, le site n’affiche rien.
2. Choisissez **Nouvelle zone de ramassage**. Donnez-lui un nom que vos clients reconnaissent, comme un comté ou un quartier, et choisissez l’**Entrepôt de destination des marchandises**.
3. Dans **Codes postaux**, saisissez les codes desservis, séparés par des virgules ou un par ligne. Un code terminé par * couvre tous les codes qui commencent pareil. Utilisez **Villes** seulement quand les adresses n’ont pas de code postal. Une adresse n’appartient qu’à une zone : deux zones en service ne peuvent pas partager un code.
4. Cochez les **Jours de ramassage**, puis réglez les heures avec **De** et **Jusqu’à**.
5. Réglez l’heure limite avec **Réserver ce nombre de jours avant** et **Réserver avant**. Avec 1 jour et 17:00, un ramassage du mardi se réserve jusqu’au lundi 17:00, dans le fuseau horaire de votre entreprise. Vous pouvez limiter les **Ramassages par jour**.
6. Choisissez le **Prix** : **Gratuit**, **Par ramassage** ou **Par colis**, avec son **Montant**. Vous pouvez le rendre gratuit au-delà d’un nombre de colis avec **Gratuit à partir de ce nombre de colis**, et ajouter des **Frais de ramassage manqué**. Choisissez **Enregistrer**.
7. Sur la zone enregistrée, utilisez **Dates ajoutées et bloquées** pour ajouter une date hors des jours habituels ou bloquer un jour férié, puis **Ajouter la date**.

## Ensuite
Le menu du site gagne un lien vers le **Calendrier de ramassage**. Un visiteur saisit son code postal et voit la zone, les heures, l’heure limite, le prix et les dates encore ouvertes sur huit semaines. Un code postal hors de toute zone l’indique, avec un lien pour vous contacter.

## Exemple
Une entreprise ramasse dans le comté de Broward chaque mardi et jeudi de 9:00 à 17:00, réserve jusqu’à la veille 17:00 et facture 15,00 par ramassage, gratuit à partir de 3 colis. Elle saisit les codes 330* et 333*, bloque Thanksgiving et ajoute un samedi avant Noël.

## Si l’action suivante n’est pas disponible
Décochez **Cette zone est en service** pour cesser de proposer une zone sans la perdre. Si l’enregistrement est refusé parce qu’un code est déjà desservi, modifiez ou arrêtez d’abord l’autre zone. Changer un prix ne modifie jamais un ramassage déjà réservé : le prix est fixé à la réservation.

[![Ramassage à domicile](/help/media/operations-v2/fr-door-pickup.png)](/help/media/operations-v2/fr-door-pickup.png)

Exemple fictif sur les vraies commandes de l’application. Les options dépendent de la fiche et de vos accès. Sélectionnez l’image pour l’agrandir.
