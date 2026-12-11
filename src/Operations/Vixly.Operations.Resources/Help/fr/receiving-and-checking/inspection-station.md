---
slug: inspection-station
title: Contrôler un colis au poste de contrôle
summary: Enregistrer état, mesures et photos après la réception d’un colis.
section: receiving-and-checking
order: 40
permissions: [ops.inspection.check]
conditions: []
routes: [/staff/inspection, /staff/inspection/{parcelId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/InspectionPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/InspectionCheckForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Le poste de contrôle enregistre la vérification physique du colis chez {brandName}. Utilisez l’étiquette d’identification de l’entrepôt, sans supposer que le suivi du transporteur identifie le bon carton. Ce contrôle porte sur l’état et les mesures ; une inspection de conformité peut rester nécessaire.

## Étapes
1. Ouvrez **Poste d'inspection**. Scannez ou saisissez l’identifiant dans **Scannez l'étiquette d'identification**, puis choisissez **Ouvrir**.
2. Comparez colis, client et expédition affichés avec le carton devant vous. Arrêtez-vous si les étiquettes ne correspondent pas.
3. Renseignez **État**, le poids et les dimensions dans les unités affichées. Mesurez le carton réel, sans recopier une estimation de boutique.
4. Ajoutez la photo du colis demandée. Ajoutez des photos des dégâts si le colis n’est pas intact, et de l’étiquette si nécessaire.
5. Pour un contrôle de conformité supplémentaire, utilisez **Mettre de côté pour une inspection de conformité** et indiquez pourquoi. Cela ne constitue pas une inspection terminée.
6. Choisissez **Enregistrer et scanner le suivant**. Lisez le résultat avant de scanner le suivant.

## Et ensuite
Lisez les blocages et instructions affichés. Un colis mesuré peut encore attendre des renseignements client ou une inspection. Vérifiez sa fiche avant de l’envoyer au poste suivant ; enregistrer les mesures ne signifie pas qu’il peut partir.

## Exemple concret
Pour un carton de 1 lb mesurant 8 × 6 × 4 in, saisissez ces valeurs seulement si le formulaire affiche ces unités. En configuration métrique, mesurez ou convertissez dans les unités affichées. Choisissez l’état observé, ajoutez la photo initiale et les preuves de dommage requises, puis enregistrez. Rouvrez le colis : mesures, état et photo doivent correspondre. Une nouvelle visite indique qu’il s’agit d’un nouveau contrôle.

## Si l’action suivante est indisponible
Des mesures ou une photo initiale obligatoire manquantes empêchent la fin du contrôle. Le motif associé à la case de conformité explique une orientation, pas une note générale. Si le carton est suspect, réservez-le pour inspection avec un motif. Enregistrer les mesures ne supprime pas les blocages d’identification, de douane ou de conformité.

## Sur cet écran
1. État Intact Endommagé Mouillé Ouvert ou rescotché Contenu manquant; 2. Poids (lb); 3. Colis.

[![Contrôler un colis au poste de contrôle](/help/media/operations-v2/fr-inspection-station.png)](/help/media/operations-v2/fr-inspection-station.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
