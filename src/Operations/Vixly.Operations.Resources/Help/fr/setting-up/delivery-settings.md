---
slug: delivery-settings
title: Paramètres de livraison
summary: Les paramètres définissent comment votre entreprise enregistre la livraison à domicile, les justificatifs demandés et la suite des tentatives infructueuses.
section: setting-up
order: 200
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/delivery]
related: [pickup-settings, payment-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliverySettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DriverNearbySettingsPanel.razor
updated: 2026-12-10
review: needs-review
---

Les paramètres définissent comment {brandName} enregistre la livraison à domicile, les justificatifs demandés et la suite des tentatives infructueuses. Vérifiez la procédure de l’entreprise avant modification. Ces choix préparent le travail ; ils ne créent pas de tournée, n’affectent pas de chauffeur et n’enregistrent pas de remise.

## Étapes
1. Ouvrez **Paramètres de livraison** et consultez **Comment les livreurs enregistrent leurs arrêts**. Lisez les méthodes avant d’en choisir une si la modification est possible.
2. Vérifiez **Preuve à la porte** et son indication, puis sélectionnez les justificatifs prévus.
3. Dans **Livraisons échouées**, consultez **Tentatives avant d’abandonner** et la suite après ces tentatives.
4. Vérifiez **Paiement**, notamment **Accepter le paiement à la livraison**, et l’explication sur les espèces.
5. Consultez **Prévenir les clients par courriel quand leur envoi part en livraison** puis choisissez **Enregistrer** si disponible.
6. Dans **Chauffeur proche**, cochez **Prévenir le client quand le chauffeur est proche**, réglez les **Minutes avant l'arrivée** (2 à 30) et choisissez **Par e-mail**, **Par texto** ou **Par texto et e-mail**, puis **Enregistrer l'avis chauffeur proche**. Le client est prévenu une fois par arrêt, pour les livraisons et les ramassages, quand l'adresse est sur la carte.

## Et ensuite
Lisez le résultat et rouvrez le formulaire pour confirmer les choix. Une tentative et une remise réussie sont des résultats différents. Le personnel doit encore enregistrer le résultat réel et ses justificatifs dans le parcours de livraison. Autoriser les espèces ici ne reçoit pas d’argent et ne règle aucune facture.

## Exemple concret
Choisissez téléphone ou feuille signée, preuves à la porte, avis de départ, espèces et issue des visites échouées. Vérifiez planning et écran livreur avant d’affecter une tournée réelle.

## Si l’action suivante est indisponible
Sans espèces à livraison, un impayé n’est pas admissible parce qu’un livreur est libre. La signature papier se recueille sur feuille ; la photo exige le téléphone. Fixez le traitement des échecs avant les tentatives répétées.

## Sur cet écran
1. Sur une page téléphone, au fil de la tournée (les livreurs se connectent); 2. Sur la feuille de route imprimée ; le personnel saisit les résultats ensuite; 3. Une signature.

[![Paramètres de livraison](/help/media/operations-v2/fr-delivery-settings.png)](/help/media/operations-v2/fr-delivery-settings.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
