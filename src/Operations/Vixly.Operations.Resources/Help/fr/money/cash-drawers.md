---
slug: cash-drawers
title: Ouvrir et fermer votre tiroir-caisse
summary: Le tiroir-caisse suit les espèces que vous manipulez dans un entrepôt pour votre entreprise.
section: money
order: 20
permissions: [ops.payments.take]
conditions: []
routes: [/staff/cashier/drawers, /staff/cashier/drawers/{drawerId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashDrawersPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashDrawerPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/CloseOperationsCashDrawer/CloseOperationsCashDrawerUseCase.cs
updated: 2026-11-11
review: needs-review
---

Le tiroir-caisse suit les espèces que vous manipulez dans un entrepôt pour {brandName}. Comptez l’argent réel à l’ouverture et à la fermeture.

## Étapes
1. Ouvrez **Caisses** depuis la caisse.
2. Sous **Ouvrir ma caisse**, choisissez **Entrepôt**, saisissez **Fond de caisse** puis **Ouvrir**.
3. Utilisez votre propre tiroir ouvert pour les encaissements et remboursements en espèces de cet entrepôt.
4. Ouvrez sa fiche et comparez **Entrées**, **Sorties (remboursements)** et **Espèces attendues** aux opérations.
5. À la fin, comptez les espèces et saisissez **Compté**. Expliquez tout écart dans **Note (obligatoire en cas d’écart)**.
6. Choisissez **Fermer** et vérifiez **Écart**. Ne modifiez pas le comptage pour masquer l’écart.

## Ce qui se passe ensuite
La fermeture enregistre le montant compté et l’écart. Un tiroir fermé ne peut pas servir comme tiroir ouvert pour l’opération suivante.

## Exemple concret
Vous ouvrez avec 20 réels, encaissez 30 en espèces enregistrées et remboursez 5 en espèces. Le montant attendu est 45. Comptez billets et pièces indépendamment. Si vous trouvez 43, saisissez 43 et expliquez le manque de 2 ; ne tapez pas 45 pour équilibrer. Examinez entrées, sorties, montant compté et écart sur le tiroir fermé.

## Si l’action suivante est indisponible
Le tiroir appartient à la personne et à l’entrepôt indiqués. Voir celui d’un collègue ne permet pas de le fermer comme le vôtre. Cartes et virements ne sont pas des espèces. Prendre un remboursement dans le mauvais tiroir crée un écart réel même si la facture est juste. Décrivez factuellement tout manque.

## Sur cet écran
1. Compté; 2. Note (obligatoire en cas d’écart); 3. Fermer.

[![Ouvrir et fermer votre tiroir-caisse](/help/media/operations-v2/fr-cash-drawers.png)](/help/media/operations-v2/fr-cash-drawers.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
