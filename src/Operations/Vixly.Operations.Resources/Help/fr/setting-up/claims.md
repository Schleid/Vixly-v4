---
slug: claims
title: Réclamations
summary: Traiter un envoi perdu, endommagé, incomplet ou en retard du premier avis au paiement, et se faire rembourser par les assureurs et les transporteurs.
section: setting-up
order: 72
permissions: [ops.claims.handle, ops.claims.approve, ops.insurance.manage]
conditions: []
routes: [/staff/claims/]
related: [insurance-setup, ticket-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimSettingsPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketPage.razor
updated: 2026-11-08
review: needs-review
---

**Réclamations** regroupe chez {brandName} la demande du client et les recours de l’entreprise auprès des assureurs, transporteurs ou partenaires.

## Ouvrir une réclamation
1. Ouvrez **Réclamations** et, sous **Ouvrir une réclamation**, saisissez le numéro de suivi de votre entreprise, le numéro d'envoi ou le numéro d'un colis. Avec un numéro de colis, la réclamation porte sur ce colis.
2. Choisissez ce qui s'est passé (**Perdu**, **Endommagé**, **Il manque quelque chose**, **En retard**), le jour de la découverte, le montant réclamé par le client et ce qu'il dit.
3. Cochez la case de la réclamation de l'entreprise quand aucun client ne réclame : ce que l'entreprise demande aux autres se met sous **Ce que l’entreprise réclame**.

Une réclamation par envoi et par type : une deuxième est refusée, pour que tout l'incident reste au même endroit. Une réclamation ouverte après l'échéance de l'entreprise est acceptée et marquée **Hors délai**.

Depuis un ticket de dommage ou de réclamation, **Ouvrir une réclamation** remplit le formulaire avec la référence et les mots du ticket.

## La traiter
- **Pièces** montre ce que l'on sait déjà de chaque colis (contenu et valeur déclarés, poids, reçu endommagé, photos) à côté des fichiers ajoutés (PDF, PNG ou JPEG jusqu'à 10 Mo).
- **Couverture trouvée** indique si l'envoi était assuré (certificat et police) ou les conditions de responsabilité de l'entreprise et leur plafond.
- Sous **Où cela s’est passé et qui était responsable**, confirmez la suggestion, indiquez la **Provision** (ce que l'entreprise pense payer) et enregistrez.
- Passez la réclamation **En attente du client** ou **En examen**, ou enregistrez-la comme **Déposée chez l’assureur** avec le numéro de sinistre.
- Écrivez au client, ou ajoutez une **Note interne** que le client ne voit jamais. Le client reçoit un lien par e-mail pour chaque message et pour la décision, jamais pour une note.

## Décider et régler
1. Sous **Décision et règlement**, choisissez **Acceptée en totalité**, **Acceptée en partie** ou **Refusée**, la franchise et toute vétusté ou plafond, le montant offert et le motif vu par le client.
2. Enregistrez le règlement : crédit sur le compte, remboursement ou autre moyen, le montant et une référence. L'argent lui-même passe par la comptabilité.
3. Au-delà du montant d'approbation de l'entreprise, ou s'il n'y en a pas, une personne qui peut approuver les règlements sélectionne **Approuver** d'abord, ou règle elle-même.

## Se faire rembourser et clore
Sous **Ce que l’entreprise réclame**, ajoutez les réclamations proposées d'après ce que l'on sait (la couverture du client, l'assureur de l'entreprise quand son équipe ou son entrepôt était responsable, le transporteur qui a apporté un colis reçu endommagé), ou ajoutez-en une à la main. Indiquez pour chacune son numéro, l'échéance de l'avis, ce qui a été reçu et où elle en est. L'avis à donner en premier s'affiche en haut. Quand la réclamation du client est réglée ou refusée et que rien n'est en attente, sélectionnez **Clore la réclamation**.

## Réglages
Dans **Assurance**, sous **Réglages des réclamations**, la personne qui gère l'assurance fixe le montant qu'un gestionnaire règle seul et les jours pour réclamer chaque type (vide : aucune échéance). Modifier le montant vous demande de confirmer votre identité.

Cochez **Les clients peuvent ouvrir des réclamations sur le portail client** pour autoriser leur création depuis un envoi enregistré. Désactivé par défaut; le suivi reste disponible.

## Sur cet écran
1. Numéro de suivi, d’envoi ou de colis; 2. Ce qui s’est passé Perdu Endommagé Il manque quelque chose En retard; 3. Constaté le.

[![Réclamations](/help/media/operations-v2/fr-claims.png)](/help/media/operations-v2/fr-claims.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
