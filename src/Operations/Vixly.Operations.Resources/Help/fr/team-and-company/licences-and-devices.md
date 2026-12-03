---
slug: licences-and-devices
title: Approuver les appareils et demander une libération de licence
summary: Identifier un appareil, approuver une demande ou demander la libération de sa licence et bloquer un appareil perdu.
section: team-and-company
order: 50
permissions: [ops.devices.view]
conditions: []
routes: [/staff/devices, /staff/devices/{deviceId:guid}]
related: [billing-plan-and-licences, this-device]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/DevicesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/LicenceTable.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/DeviceDetailPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeviceEndpoints.cs
updated: 2026-11-19
review: needs-review
---

Une licence couvre un appareil utilisé chez {brandName}, et non une personne. Identifiez l’ordinateur ou le téléphone avant de modifier son accès : plusieurs personnes peuvent utiliser le même poste d’entrepôt.

## Trouver l’appareil
Le Propriétaire et les Administrateurs ouvrent **Facturation, forfait et licences**, puis la liste **Licences**. Les autres personnes ayant accès aux appareils utilisent leur liste disponible. Ouvrez le nom de l’appareil et vérifiez son numéro, son type, son navigateur, le demandeur et sa dernière utilisation. La liste distingue les licences occupées ou libres, les demandes et les appareils dont l’accès est terminé.

## Approuver une demande
Vérifiez le demandeur et l’usage prévu de l’appareil en attente. Si ces actions sont proposées, choisissez **Approuver** ou **Refuser**, puis confirmez votre identité. L’approbation exige une licence libre et un accès admissible pour l’entreprise. Une demande ne réserve pas une licence.

## Retirer un appareil
1. Ouvrez l’appareil actif devenu inutile.
2. Choisissez le **Motif**, puis **Demander la libération** et confirmez votre identité.
3. Attendez la décision par e-mail. Pendant l’examen, l’appareil fonctionne et occupe toujours sa licence.
4. Pour reprendre une demande normale en attente, choisissez **Retirer la demande** et confirmez votre identité.

Aucun quota ne permet une libération automatique. Demander la libération ne crée pas immédiatement une place pour un nouvel ordinateur.

## Perte ou vol
Choisissez **Bloquer** pour un appareil actif perdu ou volé. Son accès cesse immédiatement, mais sa licence reste occupée jusqu’à l’approbation de la libération. Bloquer ne libère donc pas une licence. Examinez séparément un éventuel avertissement lié au pays avant de débloquer un appareil.

## Exemple
Vous passez de cinq à trois licences au renouvellement, mais quatre appareils en occupent encore. Demandez tôt la libération du poste retiré et vérifiez son approbation. Une demande sans réponse ou un appareil perdu en attente d’examen compte encore. Si trop d’appareils occupent une licence au renouvellement, la réduction prévue est annulée et le Propriétaire reçoit un e-mail.
