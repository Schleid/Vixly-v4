---
slug: supplies-stock
title: Recibir, trasladar y contar suministros
summary: El stock registra materiales de embalaje de su empresa.
section: money
order: 80
permissions: [ops.supplies.stock]
conditions: []
routes: [/staff/supplies/stock]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyStockPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Supplies/SupplyStockForms.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsSupplyStockEndpoints.cs
updated: 2026-11-11
review: needs-review
---

El stock registra materiales de embalaje de {brandName}. Es distinto de los paquetes de clientes y sus conteos de paquetes no declarados.

## Pasos
1. Abra **Inventario de suministros** y seleccione el almacén.
2. Para recibir, utilice **Recibir suministros**, seleccione **Suministro**, indique cantidad real y referencia, luego **Agregar al inventario**.
3. Para corregir, utilice **Ajustar el inventario**, indique **Más o menos** positivo o negativo, motivo y nota, luego **Ajustar**.
4. Para trasladar, indique destino y cantidad en **Enviar a otro almacén**. Elija **Enviar** únicamente para los materiales realmente enviados.
5. El destino confirma la llegada con **Recibido aquí**. El tránsito es distinto del stock disponible.
6. Utilice **Empezar un conteo** para contar físicamente. Revise las líneas antes de cerrar; el cierre corrige esas existencias.

## Qué sucede después
Revise cantidades disponibles y en tránsito. Investigue niveles bajos y diferencias inesperadas antes de otro ajuste.

## Ejemplo práctico
Llegan diez cajas de embalaje a MIA: reciba diez unidades del suministro correcto con referencia de proveedor o albarán. Enviar cuatro a otro almacén crea tránsito; destino confirma al llegar físicamente. Si hay cinco en estante frente a seis registradas, investigue y corrija o cuente con motivo, sin recepción ni traslado ficticio.

## Si la siguiente acción no está disponible
Los suministros son materiales de embalaje, no paquetes de clientes. Un ajuste negativo retira stock: revise signo y almacén. Cerrar un conteo corrige sus líneas; introduzca cantidades reales independientemente de lo previsto. El tránsito todavía no está disponible en destino.

## En esta pantalla
1. Existencia; 2. Recibir suministros; 3. Ajustar el inventario.

[![Recibir, trasladar y contar suministros](/help/media/operations-v2/es-supplies-stock.png)](/help/media/operations-v2/es-supplies-stock.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
