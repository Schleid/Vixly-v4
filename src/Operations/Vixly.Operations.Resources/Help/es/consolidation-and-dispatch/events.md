---
slug: events
title: Leer y registrar eventos
summary: Los eventos explican el recorrido de un paquete, envío o despacho de su empresa.
section: consolidation-and-dispatch
order: 60
permissions: [ops.events.view, ops.events.add]
conditions: []
routes: [/staff/events, /staff/events/{kind}/{id:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Events/EventsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Events/EventTimelinePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsEventEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Los eventos explican el recorrido de un paquete, envío o despacho de {brandName}. Revise el historial antes de añadir información.

## Pasos
1. Abra eventos y busque el objeto por su número.
2. Abra su historial y compruebe tipo, número, fechas y almacén.
3. Utilice filtros y paginación para distinguir entradas antiguas de eventos aún no ocurridos.
4. Si aparece el formulario, elija evento y causa reales e indique hora, lugar y nota solicitados.
5. Revise por separado información visible al cliente y notas internas antes de enviar la acción ofrecida.
6. Revise el historial resultante. No registre salidas, entregas ni excepciones solo para completar el seguimiento.

## Qué sucede después
La visibilidad y los avisos dependen del evento y la configuración. Una nota no sustituye recepción, despacho ni prueba de entrega.

## Ejemplo práctico
Para un retraso, abra el número exacto y lea los eventos en orden, internos y visibles al cliente según se ofrezcan. Para una excepción real, elija evento, causa, hora y lugar y una explicación factual apropiada. Compruebe la entrada antes de comunicar el seguimiento.

## Si la siguiente acción no está disponible
Una nota no inventa llegada ni salida. Los movimientos se establecen mediante recepción, transporte o entrega. Un evento de despacho afecta varios paquetes: verifique tipo y número. Transportista y lote internos no son automáticamente públicos.

## En esta pantalla
1. Nota (solo personal); 2. Causa (retraso o incidencia) — elija para un retraso o incidencia —; 3. Línea para el cliente (opcional).

[![Leer y registrar eventos](/help/media/operations-v2/es-events.png)](/help/media/operations-v2/es-events.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
