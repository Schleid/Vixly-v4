---
slug: releases-and-revoking
title: Decidir una liberación o revocar un dispositivo
summary: Revise cada solicitud, registre el motivo y distinga liberar una licencia de detener el acceso.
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

Control revisa todas las solicitudes de liberar una licencia Vixly. Ya no existe un cupo de liberaciones automáticas. Compruebe por separado el acceso del dispositivo y si sigue ocupando una licencia.

## Decidir una liberación
1. Abra la sección de licencias de la empresa y el dispositivo pendiente de revisión.
2. Compruebe la empresa, número, motivo, último uso e historial. Identifique el dispositivo físico correcto.
3. Escriba una **Nota** que explique su decisión.
4. Seleccione **Aprobar la liberación** o **Rechazar la liberación** y confirme su identidad.
5. Lea el resultado y vuelva a comprobar el dispositivo y las licencias ocupadas. La empresa recibe la decisión por correo.

Una solicitud normal pendiente permite que el dispositivo siga funcionando y ocupando su licencia. Aprobar libera la licencia; rechazar no. La empresa puede retirar una solicitud normal pendiente en Operations: compruebe el estado actual antes de decidir.

## Pérdida o robo
Cuando la empresa bloquea un dispositivo perdido o robado, el acceso termina inmediatamente pero la licencia sigue ocupada para revisión. Aprobar libera esa licencia. Rechazar su liberación la mantiene ocupada; no vuelve seguro reutilizar el dispositivo bloqueado.

## Revocar el acceso
Cuando se ofrece, **Revocar el dispositivo** detiene el dispositivo seleccionado mediante la acción del personal. Registre el motivo y confirme su identidad. Identifique bien un equipo compartido: puede interrumpir a varias personas. No describa un bloqueo de la empresa o una solicitud pendiente como una revocación ya realizada por Control.

## Ejemplo
El propietario programó pasar de cinco a tres licencias. Cuatro dispositivos aún las ocupan y hay una solicitud de retiro pendiente. Revísela antes de renovar: solicitar no basta para cumplir el objetivo. Si quedan demasiados dispositivos, la reducción se cancela y se avisa al Propietario.
