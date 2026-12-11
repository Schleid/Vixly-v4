---
slug: pickup-counter
title: Remettre les colis au comptoir de retrait
summary: Le retrait remet les colis réels à une personne admissible pour votre entreprise.
section: at-destination
order: 40
permissions: [ops.pickup.release]
conditions: []
routes: [/staff/pickup, /staff/pickup/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupReleaseForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsPickupEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Le retrait remet les colis réels à une personne admissible pour {brandName}. Vérifiez colis et justificatifs avant remise.

## Étapes
1. Ouvrez le comptoir du bon entrepôt et retrouvez l’expédition.
2. Vérifiez destinataire, colis présents, blocages et paiement. Suivez la facturation ou le paiement proposé avant remise.
3. La remise couvre les colis prêts affichés dans cet entrepôt. Comparez chaque identifiant à son étiquette physique avant remise.
4. Complétez les preuves demandées : type de collecteur, code, contrôle d’identité, photo ou signature selon le cas.
5. Examinez la pièce d’identité mais saisissez seulement les quatre derniers caractères demandés, jamais le numéro entier.
6. Choisissez **Remettre** après tous les contrôles. Lisez le résultat avant un autre colis ou client.

## Ce qui se passe ensuite
La remise enregistre colis sélectionnés et preuves. Les colis absents, bloqués ou impayés ne deviennent pas remis parce que d’autres ont été retirés.

## Exemple concret
Marc retire l’expédition d’Ana. Vérifiez qu’il est destinataire ou collecteur nommé admissible. Comparez chaque identifiant prêt aux cartons. Réglez les conditions proposées de facturation et paiement, puis code, identité, photo et signature requis. Saisissez seulement les quatre derniers caractères d’identité demandés. Remettez après tous les contrôles et vérifiez le reçu de remise.

## Si l’action suivante est indisponible
La remise couvre les colis prêts ici, pas un carton absent ou bloqué. La signature est celle du collecteur, pas du collègue. Si le formulaire manque, vérifiez disponibilité, douane, blocages, stockage facturé et paiement. Ne copiez pas un numéro d’identité complet dans les quatre derniers caractères.

## Sur cet écran
1. Le destinataire Marc Dubois; 2. Pièce présentée Carte d’identité Passeport Permis de conduire Autre pièce; 3. Ses 4 derniers caractères.

[![Remettre les colis au comptoir de retrait](/help/media/operations-v2/fr-pickup-counter.png)](/help/media/operations-v2/fr-pickup-counter.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
