---
slug: stock-counts
title: Cuente los paquetes no declarados en estantería
summary: Compare la lista de paquetes no declarados con las cajas físicamente presentes.
section: receiving-and-checking
order: 90
permissions: [ops.parcels.assign]
conditions: []
routes: [/staff/parcels/counts/, /staff/parcels/counts/{countId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StockCountsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StockCountPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStockCountEndpoints.cs
updated: 2026-11-11
review: needs-review
---

El conteo comprueba los paquetes no declarados conservados por {brandName}. No es un inventario de suministros ni demuestra que se revisaron todos los envíos de la empresa. Compruebe cajas y ubicaciones reales en lugar de rellenar la lista de memoria.

## Pasos
1. Abra **Conteos**. Elija el almacén y **Iniciar el conteo**, o continúe su conteo abierto.
2. Lea los identificadores y ubicaciones incluidos. Mantenga presente el alcance del conteo durante la revisión física.
3. Escanee o escriba el identificador y elija **Encontrado** cuando la caja esté realmente presente. Compare su etiqueta antes de guardar.
4. Investigue las cajas que no encuentre. Registre **Faltante** con una nota útil después de comprobar su ubicación. No marque encontrada una caja para terminar la lista.
5. Revise cada línea y las diferencias pendientes. Elija **Cerrar el conteo** cuando la pantalla lo permita y se hayan completado las comprobaciones.

## Qué ocurre después
Un conteo con faltantes necesita la decisión indicada en pantalla. Cerrarlo registra el conteo; no recupera la caja, asigna su propietario ni elimina retenciones. Siga la investigación y la siguiente acción prevista para cada diferencia.

## Ejemplo práctico
Inicie el conteo de paquetes no declarados de un almacén. Recorra los estantes y escanee cada identificador físicamente presente. Marque encontrado solo después de ver la caja. Para una caja ausente, indique faltante y una nota de investigación. Revise todas las líneas antes de cerrar; un faltante requiere al propietario o administrador. Este conteo no comprende suministros ni todo el inventario.

## Si la siguiente acción no está disponible
Si no reconoce el seguimiento del transportista, utilice la etiqueta identificadora del almacén. No marque encontrada una caja ausente para cuadrar totales. Una caja localizada después exige revisar su registro; cerrar el conteo no demuestra resolver la diferencia física.

## En esta pantalla
1. Escanee o escriba el identificador del paquete; 2. Encontrado; 3. Cerrar el conteo.

[![Cuente los paquetes no declarados en estantería](/help/media/operations-v2/es-stock-counts.png)](/help/media/operations-v2/es-stock-counts.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
