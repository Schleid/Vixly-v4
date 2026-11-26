---
slug: bills-and-vendors
title: Consultar y tramitar facturas de proveedores
summary: Estas facturas registran lo que su empresa debe a transportistas, agentes y proveedores.
section: money
order: 100
permissions: [ops.bills.enter, ops.bills.approve, ops.costs.view]
conditions: []
routes: [/staff/bills, /staff/bills/{billId:guid}, /staff/bills/new, /staff/vendors]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Payables/BillsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Payables/BillPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Payables/ListOperationsBills/ListOperationsBillsUseCase.cs
updated: 2026-11-11
review: needs-review
---

Estas facturas registran lo que {brandName} debe a transportistas, agentes y proveedores. Son distintas de las facturas emitidas a clientes.

## Pasos
1. Abra **Facturas de proveedores** y revise importes adeudados, vencidos y pendientes. Filtre por estado.
2. Abra una factura y compare proveedor, número, fechas, importe y justificantes.
3. Si se ofrece registrar, elija **Nueva factura**, indique proveedor, categoría, fechas e importes, luego **Guardar la factura**.
4. Asigne costes a los números correctos de despacho o envío; lo no asignado queda como coste general.
5. Si se ofrecen controles, revise la factura de otra persona y elija **Aprobar** o **Devolver (motivo obligatorio)** con explicación.
6. Registre solo un pago realmente efectuado mediante **Registrar un pago realizado** cuando aparezca, con fecha, método, importe y referencia reales.

## Qué sucede después
Una factura guardada puede quedar pendiente de aprobación. Registrar un pago efectuado no envía dinero al proveedor. Revise después el saldo restante.

## Ejemplo práctico
Un transportista factura 120 por un despacho. Seleccione ese proveedor, copie número y fechas, introduzca importe y asigne el coste al despacho correcto. El alquiler queda como gasto general, no en un envío ajeno. Tras aprobación requerida, registre el pago realmente efectuado con fecha, método y referencia y revise el saldo.

## Si la siguiente acción no está disponible
El mismo número del mismo proveedor puede ser duplicado. Quien registró no es el otro aprobador cuando se exige separación. Registrar un pago no transfiere dinero. Una asignación errónea cambia el beneficio: verifique despacho o envío antes de guardar.

## En esta pantalla
1. De Ana Pierre; 2. Para Flete Tarifa del socio Aduana Manejo y entrega Suministros comprados Alquiler Servicios públicos Otro; 3. Fecha de factura.

[![Consultar y tramitar facturas de proveedores](/help/media/operations-v2/es-bills-and-vendors.png)](/help/media/operations-v2/es-bills-and-vendors.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
