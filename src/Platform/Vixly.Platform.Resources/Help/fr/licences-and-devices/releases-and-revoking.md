---
slug: releases-and-revoking
title: Décider une libération ou révoquer un appareil
summary: Examiner chaque demande, noter le motif et distinguer libération de licence et arrêt de l’accès.
section: licences-and-devices
order: 20
permissions: [platform.licensing.approve_release, platform.licensing.manage]
conditions: []
routes: []
related: [licences-and-devices, subscriptions]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Licensing/DeviceView.razor
  - src/Platform/Vixly.Platform.Web/Features/Licensing/DevicePresenter.cs
  - src/Platform/Vixly.Platform.Application/UseCases/Licensing/ReleasePlatformDevice/ReleasePlatformDeviceUseCase.cs
  - src/Platform/Vixly.Platform.Application/UseCases/Licensing/DecidePlatformDeviceRelease/DecidePlatformDeviceReleaseUseCase.cs
  - src/Platform/Vixly.Platform.Application/UseCases/Licensing/RevokePlatformDevice/RevokePlatformDeviceUseCase.cs
updated: 2026-11-19
review: needs-review
---

Control examine chaque demande de libération d’une licence Vixly. Il n’existe plus de quota de libérations automatiques. Vérifiez séparément l’accès de l’appareil et l’occupation de sa licence.

## Décider une libération
1. Ouvrez la section des licences de l’entreprise, puis l’appareil à examiner.
2. Vérifiez l’entreprise, le numéro d’appareil, le motif, la dernière utilisation et l’historique. Identifiez le bon appareil physique.
3. Renseignez une **Note** expliquant votre décision.
4. Choisissez **Approuver la libération** ou **Refuser la libération**, puis confirmez votre identité.
5. Lisez le résultat et vérifiez à nouveau l’appareil et les licences occupées. L’entreprise reçoit la décision par e-mail.

Pendant une demande normale, l’appareil fonctionne et sa licence reste occupée. L’approbation la libère; le refus ne la libère pas. L’entreprise peut retirer une demande normale en attente dans Operations : vérifiez son état actuel avant de décider.

## Perte ou vol
Quand l’entreprise bloque un appareil perdu ou volé, l’accès cesse immédiatement mais la licence reste occupée pour examen. L’approbation libère cette licence. Refuser sa libération la laisse occupée; cela ne rend pas l’appareil bloqué sûr à réutiliser.

## Révoquer l’accès
Lorsque proposée, l’action **Révoquer l’appareil** arrête l’appareil choisi. Notez votre motif et confirmez votre identité. Identifiez soigneusement un poste partagé : plusieurs personnes peuvent être interrompues. Un blocage par l’entreprise ou une demande en attente n’est pas une révocation achevée par le personnel de Control.

## Exemple
Le propriétaire prévoit de passer de cinq à trois licences. Quatre appareils les occupent encore et une demande de retrait attend une décision. Examinez-la avant le renouvellement : la demande seule ne suffit pas. Si trop d’appareils restent, la réduction est annulée et le Propriétaire est averti.
