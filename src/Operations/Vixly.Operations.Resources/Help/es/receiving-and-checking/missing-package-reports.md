---
slug: missing-package-reports
title: Revise un reporte de paquete perdido
summary: Lea las pruebas, investigue paquetes similares y utilice las respuestas ofrecidas.
section: receiving-and-checking
order: 100
permissions: [ops.parcels.view]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketPage.razor
  - src/Operations/Vixly.Operations.Application/Tickets/OperationsTicketDepartments.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsTicketEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un reporte pide a {brandName} investigar una entrega que el cliente no encuentra. Lea el caso antes de concluir que una caja le pertenece. Dígitos de seguimiento similares sugieren algo que comprobar; no demuestran propiedad.

## Pasos
1. Abra los tickets y elija el tema de paquetes y los filtros adecuados de estado o almacén. Abra el caso correcto.
2. Compare seguimiento, transportista, mensaje y prueba de entrega. Compruebe dirección y fechas declaradas frente a las fichas reales del almacén.
3. Revise los paquetes similares ofrecidos. Abra el correspondiente y compare etiqueta, remitente y fotografías disponibles. Un final de seguimiento coincidente no basta.
4. Si se ofrecen controles de vinculación, registre la verificación realmente proporcionada antes de vincular el paquete correcto.
5. Si se ofrece un formulario de respuesta, explique claramente pruebas y siguiente paso y elija **Enviar**. Seleccione **Resolver el ticket** únicamente cuando se haya resuelto el problema.

## Qué ocurre después
Compruebe la conversación guardada y el estado del ticket. Consultar no responde ni cierra el caso. Distinga una investigación del transportista pendiente de una caja realmente encontrada y verificada. Mantenga pruebas y mensajes dentro del proceso de atención del caso de la empresa.

## Ejemplo práctico
Para un reporte entregado ayer según el transportista, compare seguimiento, fecha, dirección y pruebas. Busque posibles paquetes sin identificar y sus etiquetas y remitentes reales. Lea la conversación antes de pedir datos ya aportados. Responda o vincule un paquete solo después de confirmar cliente y caja concretos.

## Si la siguiente acción no está disponible
Un parecido es una pista, no prueba de propiedad. No asigne el paquete de otro cliente para cerrar el ticket. Explique verificaciones y pruebas pendientes. Responder no recibe un paquete, liquida una reclamación ni elimina otras retenciones.

## En esta pantalla
1. Mensaje; 2. Resolver el ticket; 3. Enviar.

[![Revise un reporte de paquete perdido](/help/media/operations-v2/es-missing-package-reports.png)](/help/media/operations-v2/es-missing-package-reports.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
