---
slug: drive-a-route
title: Realizar y registrar su ruta
summary: Sus rutas muestran entregas asignadas por su empresa.
section: at-destination
order: 60
permissions: [ops.delivery.drive]
conditions: []
routes: [/staff/drive]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DrivePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryStopForms.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/StopWayLinks.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DriveQueueText.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeliveryEndpoints.cs
updated: 2026-12-10
review: needs-review
---

Sus rutas muestran entregas asignadas por {brandName}. Registre el resultado real de cada parada, incluso las visitas fallidas.

## Pasos
1. Abra **Mis rutas** y su ruta. Revise paradas e importes que cobrar antes de salir.
2. Use **Cómo llegar** para abrir la parada en su aplicación de mapas. En el domicilio, compare destinatario y etiquetas con el registro. Si la parada no estaba en el mapa, **Ubicar en el mapa**, luego **Usar mi ubicación** en la puerta y **Guardar la ubicación**.
3. Para entregar, introduzca **Recibido por** y los códigos, identificación, foto y firma solicitados.
4. Cobre exactamente el efectivo mostrado cuando corresponda. Si no pueden pagar, registre una visita fallida con el motivo correcto.
5. Elija **Registrar como entregado** solo después de entregar, o **Registrar como no entregado** con el motivo real.
6. Si quedan cambios en el teléfono, reconéctese y compruebe que se enviaron y aceptaron. Revise códigos sin confirmar y devuelva paquetes fallidos y dinero según el procedimiento.

## Qué sucede después
Una entrada sin conexión no queda confirmada hasta aceptarse. Cada fallo cuenta como intento y el tratamiento posterior depende de la configuración de entregas.

## Ejemplo práctico
En la parada, compare dirección, receptor e identificadores antes de pedir pruebas. Indique nombre, obtenga su propia firma, foto o código solicitados y cobre el efectivo exacto si corresponde. Si no puede pagar o recibir, registre el fallo correcto y nota, no entrega. Reconecte y revise entradas pendientes antes de terminar.

## Si la siguiente acción no está disponible
No firme por el receptor ni evite un código rechazado marcando entregado. Una entrada sin conexión espera envío y aceptación. Cada fallo afecta recogida o devolución posterior. Devuelva paquetes no entregados y efectivo real; cerrar el teléfono no los liquida.

## En esta pantalla
1. Recibido por; 2. Identificación presentada Documento de identidad Pasaporte Licencia de conducir Otra identificación; 3. Sus últimos 4 caracteres.

[![Realizar y registrar su ruta](/help/media/operations-v2/es-drive-a-route.png)](/help/media/operations-v2/es-drive-a-route.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
