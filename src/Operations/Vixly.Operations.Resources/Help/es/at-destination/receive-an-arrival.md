---
slug: receive-an-arrival
title: Recibir una llegada en su almacén
summary: La recepción en destino registra la carga llegada físicamente para su empresa.
section: at-destination
order: 10
permissions: [ops.arrivals.receive]
conditions: []
routes: [/staff/arrivals, /staff/arrivals/{dispatchId:guid}]
related: [arrival-discrepancies, customs, forwarding-from-a-hub]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La recepción en destino registra la carga llegada físicamente para {brandName}. Es distinta del escaneo de recepción del transportista en origen.

## Pasos
1. Abra llegadas, seleccione su almacén y el despacho correspondiente.
2. Compare número, origen y lotes previstos con documentos y carga.
3. Escanee cada lote recibido con **Número de consolidado, caja o paquete** y **Escanear**. Lea cada resultado.
4. Abra mediante **Abrir** los lotes que terminan allí y escanee sus paquetes. Siga la guía de tránsito para carga que continúa.
5. Revise paquetes presentes, lotes pendientes y diferencias. No registre como recibido un objeto ausente.
6. Elija **Terminar** cuando termine la recepción física y revise las diferencias generadas.

## Qué sucede después
Recibir no elimina bloqueos de aduana, impagos ni otras retenciones. Investigue faltantes y sobrantes mediante diferencias; no los oculte ajustando cantidades.

## Ejemplo práctico
En PAP, abra el despacho descargado, escanee cada lote y compare esperado y recibido. Abra unidades que terminan allí y escanee sus paquetes. El tránsito por centro sigue otro procedimiento. Termine tras comprobar físicamente; faltantes significa esperado sin escanear. Un sobrante se investiga, no autoriza añadir carga ajena.

## Si la siguiente acción no está disponible
Abrir un lote y recibir paquetes difiere de llegar un tramo de transporte. Un escaneo tardío puede recibir y resolver un faltante: revise la diferencia actual antes de otra decisión. Recibir solo no elimina aduana ni impagos.

## En esta pantalla
1. Número de consolidado, caja o paquete; 2. Resultado; 3. Nota.

[![Recibir una llegada en su almacén](/help/media/operations-v2/es-receive-an-arrival.png)](/help/media/operations-v2/es-receive-an-arrival.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
