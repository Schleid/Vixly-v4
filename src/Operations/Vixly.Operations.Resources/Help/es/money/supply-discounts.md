---
slug: supply-discounts
title: Aprobar un descuento de suministros
summary: Un descuento superior al límite requiere otro aprobador en su empresa.
section: money
order: 90
permissions: [ops.discounts.approve]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterSuppliesPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCounterSupplyEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un descuento superior al límite requiere otro aprobador en {brandName}. Revise la venta mientras el empleado atiende al cliente.

## Pasos
1. Pida ver el envío o pedido y la línea afectada.
2. Compruebe artículo, cantidad, precio y **Descuento**. Revise **Motivo** y el total resultante.
3. Abra **Aprobación** si se ofrece para ese cambio.
4. La persona que aprueba introduce en privado sus propios **Correo de quien aprueba** y **Su código o contraseña**. Nunca pida que le envíen un código o contraseña.
5. Guarde la línea con **Guardar** y lea el resultado. Un rechazo no aplica el descuento.
6. Revise el importe de línea y **Total de suministros** antes de confirmar el pedido o envío.

## Qué sucede después
La aprobación corresponde al cambio propuesto. No confirma toda la venta, no cobra un pago ni autoriza otros descuentos.

## Ejemplo práctico
El empleado propone descuento en dos cajas. Revise cantidad, precio, porcentaje, motivo y total de suministros de esa línea. Superar el límite requiere que el aprobador introduzca sus propios datos allí. Después de guardar, lea el importe nuevo real. La aprobación corresponde a esa rebaja, no a una línea anterior ni pedido ajeno.

## Si la siguiente acción no está disponible
No pida que le dicten o envíen un código o contraseña. El aprobador los introduce en privado. Un fallo no aplica el descuento; aprobar no finaliza ni paga la venta. Revise suministros antes del último paquete de mostrador.

## En esta pantalla
1. Cantidad; 2. Descuento; 3. Motivo.

[![Aprobar un descuento de suministros](/help/media/operations-v2/es-supply-discounts.png)](/help/media/operations-v2/es-supply-discounts.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
