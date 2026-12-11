---
slug: dispatch-documents
title: Préparer les documents de départ
summary: Les documents décrivent le chargement transporté pour votre entreprise.
section: consolidation-and-dispatch
order: 50
permissions: [ops.dispatches.manage]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPapersPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDispatchEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les documents décrivent le chargement transporté pour {brandName}. Vérifiez le départ actuel avant impression ou remise au transporteur.

## Étapes
1. Ouvrez le départ et comparez origine, destination, service et lots inclus.
2. Vérifiez **Envois de cette expédition** et les références maison de chaque expédition.
3. Complétez numéros maison et références d’exportation si proposés et applicables, puis **Enregistrer**.
4. Vérifiez **Lettre d’instructions de l’expéditeur**, destinataire et consignes avant de préparer le document d’instruction.
5. Utilisez **Manifeste d’expédition**, **Manifeste du colis groupé**, **LTA maison** ou **Lettre d’instructions** selon le document requis.
6. Comparez identifiants et nombres de colis avec la remise physique. Après modification, rouvrez le document actuel plutôt que réutiliser un ancien fichier.

## Ce qui se passe ensuite
Les documents reflètent le chargement et les instructions enregistrés. Téléchargement et impression n’enregistrent ni départ, ni arrivée, ni dédouanement, ni paiement.

## Exemple concret
Vérifiez la référence principale de l’étape aérienne et les numéros maison avant les lettres de transport. Vérifiez destinataire, référence d’exportation, documents et consignes dans les formalités puis enregistrez. Comparez lots et pièces du manifeste à la remise réelle et utilisez le manifeste du bon lot.

## Si l’action suivante est indisponible
La compagnie aérienne ou son agent émet la lettre principale ; l’espace enregistre sa référence et prépare les documents maison proposés. Un PDF téléchargé ne se met pas à jour seul. Imprimer ne déclare ni départ, ni douane, ni réception transporteur.

## Sur cet écran
1. Référence de déclaration d’export; 2. Facture commerciale; 3. Instructions de manutention.

## Conditions sur la lettre de transport
La case Conditions imprime les conditions de l’entreprise pour le mode de transport de l’envoi (aérien, maritime ou routier), dans la version en vigueur à la date d’enregistrement de l’envoi, avec son numéro de version. Elles se rédigent et se publient dans **Conditions et confidentialité**. Tant que l’entreprise ne les publie pas, la phrase standard s’imprime.

[![Préparer les documents de départ](/help/media/operations-v2/fr-dispatch-documents.png)](/help/media/operations-v2/fr-dispatch-documents.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
