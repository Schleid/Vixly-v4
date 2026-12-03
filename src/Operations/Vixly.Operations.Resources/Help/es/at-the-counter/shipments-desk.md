---
slug: shipments-desk
title: Utilice el escritorio de envíos
summary: Encuentre un envío, compare sus paquetes y abra los documentos disponibles.
section: at-the-counter
order: 50
permissions: [ops.shipments.view]
conditions: []
routes: [/staff/shipments/, /staff/shipments/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Shipments/ShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShipmentEndpoints.cs
updated: 2026-11-20
review: needs-review
---

El escritorio muestra los siguientes trayectos gestionados por {brandName}. Un envío agrupa instrucciones y paquetes; el seguimiento del transportista de una caja entrante es otro identificador. Compruebe cliente, ruta y destinatario antes de responder una pregunta sobre el envío.

## Pasos
1. Abra **Envíos**. Elija la vista adecuada y limite almacén, servicio o país cuando corresponda.
2. Introduzca número de envío, código de cliente o destinatario y elija **Mostrar**.
3. Abra el envío correspondiente. Compare origen, destino, destinatario, servicio y estado. Lea los mensajes que indican mercancías pendientes de instrucciones del cliente.
4. Revise paquetes recibidos y esperados. Compruebe retenciones, medidas y etiquetas en lugar de suponer que llegaron todos los anunciados.
5. Abra **Lista de empaque (PDF)** o **Factura comercial proforma (PDF)** cuando se ofrezcan y sean necesarios. No son recibos que demuestren un pago.
6. Utilice **Exportar (CSV)** para una copia de trabajo de la lista filtrada y manténgala privada.

## Qué ocurre después
Consultar un envío no cambia su servicio, liquida su factura ni despacha sus cajas. Utilice la acción concreta y compruebe el resultado. Si falta un envío, revise vista y filtros antes de crear algo nuevo o concluir que la mercancía se perdió.

## Ejemplo práctico
Busque el envío por su número o datos de cliente y destinatario. Compare servicio, origen, destino final, cantidad y estado antes de documentos. Abra paquetes individuales si una caja falta o está bloqueada: el envío reúne varios recorridos. Exporte después de aplicar los filtros previstos.

## Si la siguiente acción no está disponible
Número de envío, seguimiento del cliente y seguimiento del transportista son distintos. Un envío abierto puede no tener importe final ni seguimiento. Reservar no demuestra salida ni entrega de todas las cajas. Un envío indica **Completado** cuando todos sus paquetes se entregan o se recogen, lo que solo ocurre una vez pagado o cargado a la cuenta; entonces pasa de **Por enviar** a **Completados**. Utilice los historiales individuales para establecer los hechos.

## En esta pantalla
1. Mostrar; 2. Almacén; 3. Servicio.

[![Utilice el escritorio de envíos](/help/media/operations-v2/es-shipments-desk.png)](/help/media/operations-v2/es-shipments-desk.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
