---
slug: dispatches
title: Preparar y despachar lotes
summary: Un despacho agrupa lotes cerrados que viajan juntos para su empresa.
section: consolidation-and-dispatch
order: 40
permissions: [ops.dispatches.manage]
conditions: []
routes: [/staff/dispatches, /staff/dispatches/{dispatchId:guid}]
related: [dispatch-documents, bundles, receive-an-arrival]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchLegsPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDispatchEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un despacho agrupa lotes cerrados que viajan juntos para {brandName}. Planificación, manifiesto y movimiento real son pasos distintos.

## Pasos
1. Abra despachos y cree el trayecto con origen, destino, servicio y hora límite.
2. Abra el despacho y añada lotes compatibles con **Escanee o escriba un número de bulto** y **Añadir** o los candidatos ofrecidos.
3. Revise la lista. Añada tramos con transportista, lugares, referencias y horas en la zona mostrada.
4. Antes de **Cerrar y manifestar**, compruebe que existe al menos un lote y un tramo y revise documentos.
5. Registre las salidas y llegadas reales de cada tramo mediante sus controles cuando ocurran.
6. Si se ofrece cancelar antes de salir, utilice **Cancelar el despacho** con el motivo real; compruebe que los lotes vuelven a estar disponibles antes de planificar otro despacho.

## Qué sucede después
El manifiesto bloquea la lista de lotes. No significa que el vehículo salió ni que se recibieron los paquetes en destino.

## Ejemplo práctico
Planifique de MIA al destino PAP correcto para un servicio. Añada lotes cerrados compatibles y tramos reales con transportista, lugares, referencia y horarios. Cierre y manifieste tras revisar. Cuando salga el primer vehículo, registre la hora real. Los otros tramos son distintos del escaneo receptor en destino.

## Si la siguiente acción no está disponible
Se necesita al menos un lote y un tramo antes de cerrar. Un lote manifestado no se cambia como embalaje libre. Use la zona horaria mostrada. Cancelar antes de salir libera lotes; no equivale a fallo de entrega tras viajar.

## En esta pantalla
1. Transportista Sin transportista (camión propio); 2. Modo Aéreo Marítimo Terrestre; 3. Salida.

[![Preparar y despachar lotes](/help/media/operations-v2/es-dispatches.png)](/help/media/operations-v2/es-dispatches.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
