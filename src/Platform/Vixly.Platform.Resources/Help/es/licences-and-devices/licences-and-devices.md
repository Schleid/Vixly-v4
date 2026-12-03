---
slug: licences-and-devices
title: Revisar las licencias y dispositivos de una empresa
summary: Revise el uso de licencias, los dispositivos pendientes y las solicitudes de liberación.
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

La sección **Licencias** de una empresa en Control muestra qué dispositivos ocupan sus licencias Vixly. Abra la empresa correcta y compruebe su identidad frente a la solicitud de soporte.

## Leer la lista
1. Compruebe **Licencias**: las licencias ocupadas y compradas son cantidades distintas.
2. Revise las solicitudes de nuevos dispositivos y **Liberaciones en revisión**. Un dispositivo nuevo pendiente no ocupa una licencia.
3. En **Licencias**, revise primero las licencias ocupadas, luego las libres, los dispositivos solicitados y los que terminaron.
4. Abra el nombre del dispositivo para ver su número, tipo, estado y último uso. Una fecha antigua exige investigar; no demuestra que deba retirarlo.

## Entender las licencias ocupadas
Un dispositivo activo ocupa una licencia. Una solicitud normal de liberación también la ocupa mientras el dispositivo sigue funcionando. Un dispositivo perdido o robado puede estar bloqueado y conservar su licencia hasta la decisión. No prometa una licencia libre basándose solo en solicitudes o en el estado bloqueado.

## Ejemplo
Una empresa compró cinco licencias. Tiene cuatro dispositivos activos y uno pendiente de liberación: las cinco siguen ocupadas. Aprobar otro exige una licencia realmente libre o capacidad comprada y utilizable. El propietario y los administradores aprueban sus nuevos dispositivos en Operations; Control revisa las solicitudes de liberación.

Si hay una reducción programada al renovar, compare su objetivo con los dispositivos que aún ocupan licencias. Solicitar liberar no significa haber liberado. Consulte las guías de suscripción y liberación antes de garantizar que se aplicará.
