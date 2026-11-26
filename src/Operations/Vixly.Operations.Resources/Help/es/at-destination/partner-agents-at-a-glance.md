---
slug: partner-agents-at-a-glance
title: Trabajar como agente asociado en destino
summary: Su espacio contiene el trabajo en destino asignado por su empresa.
section: at-destination
order: 70
permissions: [ops.arrivals.receive, ops.customs.record, ops.pickup.release, ops.delivery.plan, ops.delivery.drive]
conditions: [partner_agents]
routes: []
related: [receive-an-arrival, customs, pickup-counter, plan-deliveries, drive-a-route]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/OperationsNavigation.razor
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
updated: 2026-11-11
review: needs-review
---

Su espacio contiene el trabajo en destino asignado por {brandName}. Las tareas visibles dependen de su función y almacén asociado.

## Pasos
1. Inicie sesión con su cuenta y compruebe el almacén de trabajo.
2. Utilice llegadas para recibir lotes y paquetes físicamente presentes.
3. Registre aduanas solo cuando se ofrezca y exista una actualización real.
4. Utilice recogida para entregar, verificando pruebas del destinatario, identificadores y condiciones de liberación.
5. Si se ofrece reparto, prepare rutas o abra las asignadas y registre resultados reales.
6. Utilice caja solamente si la empresa permite manejar dinero en su almacén asociado. La ausencia de una acción no justifica usar la cuenta de otra persona.

## Qué sucede después
Distinga recepción en origen, llegada y entrega al cliente. Su espacio no muestra otros clientes, personal ni configuración de la empresa. Abra la ayuda de la tarea para las instrucciones completas.

## Ejemplo práctico
El asociado comienza con llegadas a su almacén y sigue aduana, recogida o reparto ofrecidos para su función. Use la guía de cada traspaso. Recibir como asociado no es recepción del transportista en origen. Si se habilita cobrar, siga caja de destino antes de entregar.

## Si la siguiente acción no está disponible
El espacio reducido es intencionado, no una consola defectuosa. No use cuenta general para otros clientes, personal o tarifas. Si el almacén es incorrecto, corrija la asignación antes de recibir o entregar. Conserve referencias exactas para coordinar.

## En esta pantalla
1. ATENCIÓN AL CLIENTE; 2. OPERACIONES DE ALMACÉN.

[![Trabajar como agente asociado en destino](/help/media/operations-v2/es-partner-agents-at-a-glance.png)](/help/media/operations-v2/es-partner-agents-at-a-glance.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
