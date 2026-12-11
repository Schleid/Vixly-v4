---
slug: dispatch-documents
title: Preparar documentos de despacho
summary: Los documentos describen la carga transportada para su empresa.
section: consolidation-and-dispatch
order: 50
permissions: [ops.dispatches.manage]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPapersPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Dispatch/DispatchPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDispatchEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Los documentos describen la carga transportada para {brandName}. Revise el despacho actual antes de imprimir o entregarlos al transportista.

## Pasos
1. Abra el despacho y compare origen, destino, servicio y lotes incluidos.
2. Revise **Envíos de este despacho** y las referencias internas de cada envío.
3. Complete números internos y referencias de exportación cuando aparezcan y correspondan; elija **Guardar**.
4. Revise **Carta de instrucciones del remitente**, destinatario e instrucciones de manejo antes del documento.
5. Utilice **Manifiesto del despacho**, **Manifiesto del bulto**, **Guías aéreas house** o **Carta de instrucciones** según lo necesario.
6. Compare identificadores y cantidades con la entrega física. Tras cambios, abra el documento actual en lugar de reutilizar un archivo anterior.

## Qué sucede después
Los documentos reflejan la carga y las instrucciones registradas. Descargar o imprimir no registra salida, llegada, despacho aduanero ni pago.

## Ejemplo práctico
Compruebe la referencia principal del tramo aéreo y los números internos antes de las guías. Revise destinatario, referencia de exportación, documentos e instrucciones y guarde. Compare lotes y piezas del manifiesto con la entrega real y use el manifiesto del lote correcto.

## Si la siguiente acción no está disponible
La aerolínea o su agente emite la guía principal; el espacio registra la referencia y prepara los documentos internos ofrecidos. Un PDF descargado no se actualiza solo. Imprimir no registra salida, aduana ni recepción del transportista.

## En esta pantalla
1. Referencia de declaración de exportación (ITN); 2. Factura comercial; 3. Instrucciones de manejo.

## Condiciones en la guía
La casilla Condiciones imprime las condiciones de la empresa para el modo de transporte del envío (aéreo, marítimo o terrestre), en la versión vigente en la fecha en que se registró el envío, con su número de versión. Se escriben y publican en **Condiciones y privacidad**. Mientras la empresa no las publique, se imprime la frase estándar.

[![Preparar documentos de despacho](/help/media/operations-v2/es-dispatch-documents.png)](/help/media/operations-v2/es-dispatch-documents.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
