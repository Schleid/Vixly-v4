---
slug: service-providers
title: Llevar el registro de proveedores
summary: Registre los servicios externos que usa Vixly y avise a las empresas antes de que uno nuevo trate sus datos.
section: legal
order: 40
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/providers]
related: [data-requests, incidents]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/ServiceProvidersView.razor
  - src/Platform/Vixly.Platform.Domain/Compliance/PlatformServiceProvider.cs
updated: 2026-12-03
review: needs-review
---

Abra **Legal y cumplimiento** y luego **Proveedores de servicios**. El registro lista cada servicio externo que usa Vixly: qué hace, los datos que recibe, el país donde trabaja, la cuenta que usa, un enlace a su contrato y sus fechas. Un proveedor nunca se elimina. Cuando deja de usarlo, póngale una fecha de fin y queda en el registro como historial.

El acuerdo de tratamiento de datos promete a las empresas un aviso antes de que un nuevo proveedor trate sus datos. Vixly cumple esa promesa: un proveedor marcado **Trata datos de las empresas** no puede empezar antes del plazo de aviso fijado en **Plazos legales**, y cada propietario de empresa activa recibe un correo en su idioma en cuanto lo añade. La página legal pública lista los proveedores que tratan hoy los datos de las empresas.

## Pasos
1. En **Añadir un proveedor**, indique el nombre, qué hace, los datos que recibe, el país con dos letras y la cuenta que usa. Añada el enlace del contrato si lo tiene.
2. Elija **Empieza el**. Marque **Trata datos de las empresas** cuando el proveedor reciba datos de las empresas.
3. Para un proveedor que ya se usaba antes de este registro, marque **Ya en uso antes de este registro (no se envía aviso)**. No sale ningún correo y se acepta cualquier fecha de inicio.
4. Seleccione **Añadir un proveedor** y confirme con su segundo factor.
5. Cuando una empresa se oponga, escriba su **Código de la empresa** y una nota en la fila del proveedor, y seleccione **Registrar una objeción**.
6. Para dejar de usar un proveedor, elija la fecha en **Termina el** y seleccione **Terminar**.

## Conviene saber
La primera vez, registre los proveedores que encontró la auditoría de cumplimiento: el alojamiento, el servicio de red y protección, el procesador de pagos con tarjeta, el servicio de mapas, los servicios de correo y de soporte y el monitor de disponibilidad. Compruebe el contrato y el país de cada uno antes de guardar.
