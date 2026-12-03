---
slug: print-labels
title: Imprima las etiquetas de envío pendientes
summary: Encuentre los paquetes cuya etiqueta de envío falta por imprimir.
section: receiving-and-checking
order: 20
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels/labels]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/LabelsToPrintPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsShippingLabelEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La lista muestra los paquetes de {brandName} que esperan una etiqueta de envío. Es distinta de la etiqueta de identificación colocada al llegar la caja. La etiqueta sigue las instrucciones del siguiente trayecto; imprimirla no constituye una salida ni una entrega.

## Pasos
1. Abra **Etiquetas por imprimir** desde las vistas de paquetes. Elija el almacén cuando aparezca el filtro y aplique la búsqueda.
2. Lea el identificador del paquete y el código de cliente. Compruebe la caja física antes de pegar una etiqueta.
3. Si aparece una impresora del almacén, selecciónela en **Imprimir la etiqueta en** y elija **Imprimir la etiqueta de envío**. Utilice **Descargar para imprimir (PDF)** cuando se ofrezca el PDF para imprimir en su dispositivo.
4. Utilice **Imprimirlas todas** después de verificar almacén, impresora y paquetes del lote.
5. Compruebe las etiquetas impresas, pegue cada una en la caja correcta y lea el resultado mostrado.

## Qué ocurre después
Puede faltar otro requisito para imprimir. Revise la ficha en lugar de repetir la solicitud. Si cambian las instrucciones del envío, quizá deba reemplazar etiquetas ya impresas; compare las instrucciones actuales antes de utilizar una etiqueta anterior.

## Ejemplo práctico
Utilice las etiquetas de envío pendientes después de revisar y liberar el paquete. Seleccione almacén e impresora y saque la etiqueta apta o el lote ofrecido. Compare identificador, cliente y servicio antes de pegar cada etiqueta. La etiqueta pequeña de recepción y la de envío tienen funciones, impresoras y tamaños diferentes.

## Si la siguiente acción no está disponible
Un paquete bloqueado, pendiente de inspección, sin envío o sin modalidad de pago requerida puede no tener etiqueta de envío. Resuelva esa condición en su procedimiento; imprimir no la elimina. Tras fallo de impresora, compruebe lo que salió antes de repetir el lote y evitar duplicados o etiquetas cruzadas.

## En esta pantalla
1. Imprimir la etiqueta en; 2. Imprimirlas todas.

[![Imprima las etiquetas de envío pendientes](/help/media/operations-v2/es-print-labels.png)](/help/media/operations-v2/es-print-labels.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
