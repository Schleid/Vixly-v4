---
slug: licences-and-devices
title: Aprobar dispositivos y solicitar liberar una licencia
summary: Identifique un dispositivo, apruebe una solicitud o solicite liberar su licencia y bloquee un equipo perdido.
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

Una licencia cubre un dispositivo usado en {brandName}, no una persona. Identifique el ordenador o teléfono antes de cambiar su acceso: varias personas pueden compartir el equipo del almacén.

## Encontrar el dispositivo
El Propietario y los Administradores abren **Facturación, plan y licencias** y su lista de **Licencias**. Las demás personas con acceso a dispositivos usan su lista disponible. Abra el nombre del dispositivo y compruebe su número, tipo, navegador, solicitante y último uso. La lista distingue licencias ocupadas y libres, nuevas solicitudes y dispositivos cuyo acceso terminó.

## Aprobar una solicitud
Compruebe quién solicitó el dispositivo pendiente y para qué lo usará. Si se ofrecen las acciones, seleccione **Aprobar** o **Rechazar** y confirme su identidad. La aprobación requiere una licencia libre y acceso admisible para la empresa. Solicitar un dispositivo no reserva una licencia.

## Retirar un dispositivo
1. Abra el dispositivo activo que ya no necesita.
2. Elija el **Motivo**, seleccione **Solicitar liberación** y confirme su identidad.
3. Espere la decisión por correo. Mientras se revisa, el dispositivo sigue funcionando y ocupa su licencia.
4. Para retirar una solicitud normal pendiente, seleccione **Retirar la solicitud** y confirme su identidad.

No existe un cupo de liberaciones automáticas. Solicitar la liberación no deja inmediatamente una licencia para otro ordenador.

## Pérdida o robo
Seleccione **Bloquear** para un dispositivo activo perdido o robado. El acceso termina inmediatamente, pero su licencia sigue ocupada hasta aprobarse la liberación. Bloquear no libera una licencia. Revise por separado cualquier advertencia sobre el país antes de desbloquear un dispositivo.

## Ejemplo
Quiere pasar de cinco a tres licencias al renovar, pero cuatro dispositivos siguen ocupándolas. Solicite pronto la liberación del equipo retirado y compruebe que fue aprobada. Una solicitud sin respuesta o un equipo perdido pendiente de revisión sigue contando. Si quedan demasiados al renovar, se cancela la reducción programada y el Propietario recibe un correo.
