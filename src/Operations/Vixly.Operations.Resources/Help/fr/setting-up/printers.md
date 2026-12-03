---
slug: printers
title: Imprimantes d’étiquettes et programme d’impression
summary: Configurez les imprimantes d’un entrepôt pour que votre entreprise envoie les étiquettes au bon appareil.
section: setting-up
order: 60
permissions: [ops.printers.manage]
conditions: []
routes: [/staff/locations/warehouse/{warehouseId:guid}/printers/]
related: [branches-and-warehouses, storage-locations]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/PrintersPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/PrinterForm.razor
updated: 2026-10-25
review: needs-review
---

Configurez les imprimantes d’un entrepôt pour que {brandName} envoie les étiquettes au bon appareil. La définition de l’imprimante et le programme d’impression sont distincts : enregistrer une imprimante ne prouve pas que l’ordinateur exécutant le programme est connecté ou prêt.

## Étapes
1. Ouvrez **Imprimantes** à côté de l’entrepôt dans la liste des lieux.
2. Renseignez **Nom** et choisissez **Connexion**.
3. Complétez **Adresse ou nom Windows**, **Résolution (ppp)** et **Étiquettes** selon l’appareil et les étiquettes chargées. Choisissez **Ajouter**.
4. Dans **Programmes d'impression**, saisissez **Ordinateur** puis **Enregistrer** pour enregistrer le programme. Suivez les instructions et gardez sa clé de connexion privée.
5. Lorsque l’appareil et le programme sont prêts, utilisez **Imprimer une étiquette de test** pour l’imprimante enregistrée.

## Et ensuite
Vérifiez l’étiquette physique et la dernière présence du programme. Une imprimante enregistrée ne garantit pas une impression réussie. Associez correctement les supports d’identification et d’expédition. En cas d’échec, vérifiez l’entrepôt choisi, la connexion de l’imprimante et l’état du programme avant de poursuivre le travail.

## Exemple concret
Ajoutez l’imprimante avec un nom de poste clair. Choisissez le petit format d’identification ou le grand format d’expédition. En réseau, saisissez adresse et port réels ; installée, utilisez le nom Windows exact sur l’ordinateur du programme. Connectez le programme enregistré et imprimez un test.

## Si l’action suivante est indisponible
Enregistrement, connexion et format sont distincts. Conservez sûrement la clé affichée, jamais dans une capture publiée. Si le programme ne s’est jamais connecté, rescanner ne répare pas l’impression. Vérifiez le papier sorti avant de relancer.

## Sur cet écran
1. Nom; 2. Connexion Réseau Installée sur l'ordinateur; 3. Adresse ou nom Windows.

[![Imprimantes d’étiquettes et programme d’impression](/help/media/operations-v2/fr-printers.png)](/help/media/operations-v2/fr-printers.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
