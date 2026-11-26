---
slug: change-a-shipment-service
title: Cambie el servicio de un envío
summary: Revise la ruta y cambie el servicio mientras los paquetes permanezcan en origen.
section: at-the-counter
order: 60
permissions: [ops.shipments.manage]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShipmentEndpoints.cs
  - src/Operations/Vixly.Operations.Application/UseCases/Shipments/ChangeOperationsShipmentService/ChangeOperationsShipmentServiceUseCase.cs
updated: 2026-11-11
review: needs-review
---

La ficha permite cambiar el servicio del siguiente trayecto en {brandName}. El cambio afecta al envío, no al transportista que entregó originalmente una caja al almacén. Compruebe las instrucciones del cliente y el progreso físico antes de modificarlo.

## Pasos
1. Encuentre el envío en el escritorio. Confirme cliente, origen, destino y destinatario.
2. Revise cada paquete y su progreso. El control solo está disponible mientras todos permanezcan en origen; que quede una caja allí no basta.
3. Lea el servicio actual y elija el reemplazo en **Servicio** cuando aparezca el formulario.
4. Compare otra vez la elección con las instrucciones del cliente y elija **Cambiar el servicio**.
5. Lea el resultado y vuelva a abrir los detalles para confirmar el servicio guardado.

## Qué ocurre después
Las etiquetas de envío ya impresas vuelven al trabajo de impresión tras el cambio. Reemplace las etiquetas afectadas antes de utilizarlas. La acción no mueve las cajas ni demuestra un cobro. Si se rechaza el cambio o no aparece el formulario, revise la etapa actual del envío y siga el procedimiento de excepciones de la empresa.

## Ejemplo práctico
Un cliente pide cambiar de aéreo estándar a otro servicio ofrecido. Abra el envío, verifique origen y destino y revise opciones e importe recalculado. Confirme el servicio antes de guardar. Compruebe después servicio, precio y posible pago adicional; la solicitud termina cuando el registro la refleja.

## Si la siguiente acción no está disponible
El formulario solo aparece si el estado de envío y paquetes permite cambiar. No recree un envío abierto para eludir el avance de las cajas. Si el servicio no se ofrece para ese trayecto, resuelva esa cuestión en lugar de cambiar otro campo.

## En esta pantalla
1. Detalles; 2. Paquetes; 3. Costos y ganancia.

[![Cambie el servicio de un envío](/help/media/operations-v2/es-change-a-shipment-service.png)](/help/media/operations-v2/es-change-a-shipment-service.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
