---
slug: receive-packages-at-the-dock
title: Recevoir des colis à la réception de l’entrepôt
summary: Enregistrer une livraison du transporteur et scanner les colis physiquement reçus.
section: receiving-and-checking
order: 10
permissions: [ops.receiving.receive]
conditions: []
routes: [/staff/receiving, /staff/scan]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ReceivingPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ScanPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReceivingEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La réception enregistre les colis physiquement livrés à {brandName}. Une annonce client indique ce qui est attendu ; elle ne constitue pas un reçu d’entrepôt. Gardez les livraisons des transporteurs séparées et travaillez dans l’entrepôt où arrivent réellement les cartons.

## Avant de commencer
Gardez les colis et leurs étiquettes devant vous. Vérifiez l’entrepôt et l’imprimante avant d’ouvrir une livraison.

## Étapes
1. Ouvrez la réception puis choisissez **Ouvrir l'application de scan**.
2. Vérifiez l’entrepôt et l’imprimante. Dans **Nouvelle livraison : quel transporteur ?**, choisissez le transporteur, ou le choix pour un autre transporteur. Continuez une livraison ouverte uniquement s’il s’agit de la même livraison.
3. Scannez le suivi de chaque colis. Lisez le résultat avant le suivant ; un scan ne remplace pas le contrôle de l’état ou de conformité.
4. Utilisez **Endommagé** pour un colis visiblement endommagé, selon la procédure de l’entreprise.
5. À la fin de cette livraison, choisissez **Clôturer et imprimer le reçu**. Ouvrez **Imprimer le reçu** et faites signer le reçu au chauffeur.

## Et ensuite
Vérifiez le reçu et organisez le contrôle suivant. Les colis non identifiés nécessitent encore de retrouver leur propriétaire. Ne scannez pas à nouveau un carton uniquement parce que le client n’a pas encore choisi son expédition.

## Exemple concret
Un chauffeur UPS apporte trois cartons. Choisissez votre entrepôt et l’imprimante d’étiquettes, ouvrez une livraison UPS puis scannez chaque suivi une seule fois. Lisez le résultat et collez l’étiquette d’identification sur le carton correspondant. Un résultat non identifié demande encore un propriétaire ; la réception n’a pas échoué. Fermez seulement lorsque les trois cartons physiques figurent au compteur. Imprimez le reçu à faire signer puis transmettez les cartons étiquetés au contrôle.

## Si l’action suivante est indisponible
Si l’impression échoue, gardez le carton avec son numéro enregistré et corrigez l’imprimante ; le rescanner n’est pas une commande d’impression. Après interruption, reprenez la livraison ouverte plutôt que créer un doublon. Attendez l’envoi des opérations hors ligne avant fermeture. Le scan transporteur ne termine ni le contrôle physique ni l’inspection de conformité.

## Sur cet écran
1. Amazon; 2. UPS; 3. FedEx.

[![Recevoir des colis à la réception de l’entrepôt](/help/media/operations-v2/fr-receive-packages-at-the-dock.png)](/help/media/operations-v2/fr-receive-packages-at-the-dock.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.

## Sur cet écran — 2
1. Scannez le code-barres du transporteur; 2. Endommagé; 3. Clôturer et imprimer le reçu.

[![Recevoir des colis à la réception de l’entrepôt](/help/media/operations-v2/fr-receive-packages-at-the-dock-scan.png)](/help/media/operations-v2/fr-receive-packages-at-the-dock-scan.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
