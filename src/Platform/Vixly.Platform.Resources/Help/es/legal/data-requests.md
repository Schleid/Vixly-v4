---
slug: data-requests
title: Atender solicitudes sobre datos
summary: Registre una solicitud sobre datos personales, envíela a la empresa afectada y lleve un expediente fechado hasta cerrarla.
section: legal
order: 50
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/requests, /legal/requests/{RequestId:guid}, /legal/settings]
related: [service-providers, incidents]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/DataRequestsView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/DataRequestView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/ComplianceSettingsView.razor
updated: 2026-12-03
review: needs-review
---

A veces las personas escriben a TechCrafters sobre sus datos personales: para verlos, corregirlos, eliminarlos u oponerse a un uso. Abra **Legal y cumplimiento** y luego **Solicitudes sobre datos** para registrar cada una y seguirla hasta el final. El menú muestra cuántas solicitudes están vencidas.

Hay dos casos. Una solicitud sobre los datos de una empresa pertenece a esa empresa, que decide como responsable; TechCrafters se la envía según el acuerdo de tratamiento de datos. Una solicitud sobre los datos de TechCrafters, como un contacto del personal o un posible cliente, la responde TechCrafters según su política de privacidad.

## Pasos
1. En **Registrar una solicitud**, indique la fecha **Recibida**, el **Solicitante**, cómo contactarle, cómo llegó y qué pide.
2. Para datos de una empresa, escriba su código; déjelo vacío para los datos de TechCrafters. Describa la solicitud y seleccione **Registrar una solicitud**. El plazo sigue el periodo fijado en **Plazos legales**.
3. En la página de la solicitud, use **Añadir al expediente**. Elija **Enviada a la empresa** para enviar la solicitud por correo al propietario, **Respondida** cuando la persona tenga su respuesta, o **Cerrada** cuando no quede nada. Una solicitud cerrada puede reabrirse.
4. Adjunte un archivo si sirve, como la carta recibida o la respuesta enviada.

## Conviene saber
Las líneas se añaden y nunca se cambian: el expediente muestra quién hizo qué y cuándo. Una solicitud está **Vencida** cuando pasó su plazo sin respuesta ni cierre. Los plazos son propuestas hasta que el abogado de TechCrafters los confirme en **Plazos legales**.
