---
slug: receive-packages-at-the-dock
title: Reciba paquetes en la recepción del almacén
summary: Registre una entrega del transportista y escanee los paquetes recibidos físicamente.
section: receiving-and-checking
order: 10
permissions: [ops.receiving.receive]
conditions: []
routes: [/staff/receiving, /staff/scan]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ReceivingPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ScanPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReceivingEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La recepción registra los paquetes entregados físicamente a {brandName}. El anuncio de un cliente indica qué se espera; no constituye un recibo del almacén. Mantenga separadas las entregas y trabaje en el almacén donde llegan realmente las cajas.

## Antes de empezar
Tenga delante los paquetes y sus etiquetas. Compruebe el almacén y la impresora antes de abrir una entrega.

## Pasos
1. Abra la recepción y elija **Abrir la aplicación de escaneo**.
2. Compruebe almacén e impresora. En **Nueva entrega: ¿quién la trajo?**, elija el transportista o la opción para otro transportista. Continúe una entrega abierta únicamente si corresponde a la misma entrega.
3. Escanee el seguimiento de cada paquete. Lea el resultado antes del siguiente; escanear no sustituye la revisión del estado ni la inspección de cumplimiento.
4. Utilice **Dañado** si el paquete presenta daños visibles, siguiendo el procedimiento de la empresa.
5. Al terminar esa entrega, elija **Cerrar e imprimir el recibo**. Abra **Imprimir el recibo** y pida al conductor que firme el recibo.

## Qué ocurre después
Revise el recibo y organice la siguiente inspección. Los paquetes sin identificar todavía necesitan un propietario comprobado. No vuelva a escanear una caja solo porque el cliente aún no haya elegido el envío posterior.

## Ejemplo práctico
Un conductor UPS trae tres cajas. Seleccione almacén e impresora, abra una entrega UPS y escanee cada seguimiento una sola vez. Lea el resultado y pegue la etiqueta identificadora en su caja correspondiente. Un resultado sin identificar requiere un propietario; la recepción no falló. Cierre solo cuando las tres cajas físicas aparezcan en el contador. Imprima el recibo para la firma y pase las cajas etiquetadas a revisión.

## Si la siguiente acción no está disponible
Si falla la impresión, conserve la caja con su número registrado y resuelva la impresora; volver a escanear no es una orden de impresión. Tras una interrupción, continúe la entrega abierta en lugar de crear otra. Espere el envío de operaciones sin conexión antes de cerrar. El escaneo no completa la revisión física ni la inspección de cumplimiento.

## En esta pantalla
1. Amazon; 2. UPS; 3. FedEx.

[![Reciba paquetes en la recepción del almacén](/help/media/operations-v2/es-receive-packages-at-the-dock.png)](/help/media/operations-v2/es-receive-packages-at-the-dock.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.

## En esta pantalla — 2
1. Escanee el código de barras del transportista; 2. Dañado; 3. Cerrar e imprimir el recibo.

[![Reciba paquetes en la recepción del almacén](/help/media/operations-v2/es-receive-packages-at-the-dock-scan.png)](/help/media/operations-v2/es-receive-packages-at-the-dock-scan.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
