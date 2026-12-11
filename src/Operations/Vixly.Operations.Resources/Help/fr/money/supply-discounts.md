---
slug: supply-discounts
title: Approuver une remise sur les fournitures
summary: Une remise dépassant la limite nécessite un approbateur distinct chez votre entreprise.
section: money
order: 90
permissions: [ops.discounts.approve]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterSuppliesPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCounterSupplyEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Une remise dépassant la limite nécessite un approbateur distinct chez {brandName}. Examinez la vente pendant que le collègue sert le client.

## Étapes
1. Demandez à voir l’expédition ou la commande et la ligne concernée.
2. Vérifiez article, quantité, prix et **Remise**. Examinez **Motif** et le total obtenu.
3. Dépliez **Approbation** si proposé pour cette modification.
4. L’approbateur saisit lui-même **E-mail de l’approbateur** et **Son code ou mot de passe** en privé. Ne demandez jamais l’envoi d’un code ou mot de passe.
5. Enregistrez la ligne avec **Enregistrer** et lisez le résultat. Un refus n’applique pas la remise.
6. Vérifiez le montant de ligne et **Total des fournitures** avant confirmation de la commande ou expédition.

## Ce qui se passe ensuite
L’approbation concerne la modification proposée. Elle ne confirme pas toute la vente, ne prend pas de paiement et n’autorise pas d’autres remises.

## Exemple concret
Le collègue propose une remise sur deux cartons. Vérifiez quantité, prix, pourcentage, motif et total des fournitures de cette ligne. Un dépassement exige que l’approbateur saisisse lui-même ses informations sur cette ligne. Après enregistrement, lisez le nouveau montant réel. L’approbation vise cette remise, pas une ancienne ligne ni la commande d’un autre client.

## Si l’action suivante est indisponible
Ne demandez pas qu’on vous dicte ou envoie un code ou mot de passe. L’approbateur le saisit en privé. Un échec n’applique pas la remise ; une approbation ne finalise ni ne paie la vente. Vérifiez les fournitures avant le dernier colis du comptoir.

## Sur cet écran
1. Quantité; 2. Remise; 3. Motif.

[![Approuver une remise sur les fournitures](/help/media/operations-v2/fr-supply-discounts.png)](/help/media/operations-v2/fr-supply-discounts.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
