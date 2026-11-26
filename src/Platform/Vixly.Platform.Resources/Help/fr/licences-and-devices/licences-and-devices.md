---
slug: licences-and-devices
title: Examiner les licences et appareils d’une entreprise
summary: Lire l’utilisation des licences, les appareils en attente et les demandes de libération.
section: licences-and-devices
order: 10
permissions: [platform.licensing.view]
conditions: []
routes: [/devices/{DeviceId:guid}]
related: [company-page, releases-and-revoking, subscriptions]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Licensing/TenantLicensing.razor
  - src/Platform/Vixly.Platform.Web/Features/Licensing/TenantLicenceList.razor
  - src/Platform/Vixly.Platform.Web/Features/Licensing/DeviceView.razor
updated: 2026-11-19
review: needs-review
---

La section **Licences** de l’entreprise dans Control montre les appareils qui occupent ses licences Vixly. Ouvrez la bonne entreprise et comparez son identité à la demande d’assistance.

## Lire la liste
1. Vérifiez **Licences** : les licences occupées et achetées sont deux nombres distincts.
2. Examinez les demandes de nouveaux appareils et **Libérations en examen**. Un nouvel appareil en attente n’occupe pas de licence.
3. Dans **Licences**, consultez d’abord les licences occupées, puis les libres, les demandes et les appareils dont l’accès est terminé.
4. Ouvrez le nom d’un appareil pour vérifier son numéro, son type, son état et sa dernière utilisation. Une ancienne utilisation invite à enquêter; elle ne prouve pas que l’appareil peut être retiré.

## Comprendre les licences occupées
Un appareil actif occupe une licence. Une demande normale de libération l’occupe aussi pendant que l’appareil continue de fonctionner. Un appareil perdu ou volé peut être bloqué tout en occupant sa licence jusqu’à la décision. Ne promettez pas une licence libre d’après le nombre de demandes ou l’état bloqué.

## Exemple
L’entreprise a acheté cinq licences : quatre appareils sont actifs et un attend sa libération. Les cinq licences restent occupées. Un nouvel appareil exige une licence réellement libre ou une capacité achetée et utilisable. Le propriétaire et les administrateurs approuvent leurs nouveaux appareils dans Operations; Control examine les demandes de libération.

Si une réduction est prévue au renouvellement, comparez la cible aux appareils occupant encore une licence. Une demande n’est pas une libération achevée. Consultez les guides d’abonnement et de libération avant de garantir son application.
