---
slug: bundles
title: Preparar y cerrar un lote
summary: Los lotes agrupan paquetes aptos para transporte en su empresa.
section: consolidation-and-dispatch
order: 10
permissions: [ops.bundles.manage]
conditions: []
routes: [/staff/bundles, /staff/bundles/{bundleId:guid}]
related: [fill-a-bundle, hub-bundles, repack-boxes]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/NewBundleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/BundlePage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Bundles/GetOperationsBundle/GetOperationsBundleUseCase.cs
updated: 2026-11-11
review: needs-review
---

Los lotes agrupan paquetes aptos para transporte en {brandName}. Cerrar un lote termina el embalaje, pero no demuestra su salida.

## Pasos
1. Abra **Consolidados** y **Nuevo consolidado** para elegir almacén, destino, servicio, tipo y base de tamaño.
2. Introduzca el objetivo en las unidades mostradas cuando corresponda y elija **Abrir consolidado**.
3. Compruebe destino y servicio antes de pasar el lote al puesto de llenado.
4. Revise paquetes y envíos después de llenarlo. Resuelva rechazos y diferencias antes del cierre.
5. Pese y mida el lote embalado. Introduzca peso bruto y dimensiones reales, luego **Cerrar**.
6. Utilice **Imprimir etiqueta**. Un lote cerrado no se reabre ni admite más paquetes; si se ofrece anular, indique el motivo y prepare otro lote.

## Qué sucede después
El lote cerrado puede seleccionarse para un despacho compatible. Otra guía explica lotes de tránsito, destinos posteriores y contenido anidado.

## Ejemplo práctico
Agrupe paquetes para el destino y servicio correctos y revise listas antes de cerrar. El objetivo no sustituye pesar la unidad embalada. Introduzca peso bruto y tres medidas al cerrar, imprima y pegue la etiqueta. Mantenga número y unidad física juntos hasta el despacho.

## Si la siguiente acción no está disponible
Un lote cerrado no se reabre ni recibe más paquetes. Si el contenido es incorrecto, utilice la anulación ofrecida antes de avanzar a un despacho y prepare otro. Un paquete rechazado permanece fuera físicamente. Cerrar embalaje es distinto de manifestar o registrar la salida del vehículo.

## En esta pantalla
1. Peso bruto (lb); 2. Largo (in); 3. Ancho (in).

[![Preparar y cerrar un lote](/help/media/operations-v2/es-bundles.png)](/help/media/operations-v2/es-bundles.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
