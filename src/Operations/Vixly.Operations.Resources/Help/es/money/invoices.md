---
slug: invoices
title: Buscar y leer una factura
summary: Las facturas muestran los cargos de su empresa, los pagos y el saldo.
section: money
order: 50
permissions: [ops.invoices.view]
conditions: []
routes: [/staff/invoices, /staff/invoices/{invoiceId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoicesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoicePage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Billing/GetOperationsInvoice/GetOperationsInvoiceUseCase.cs
updated: 2026-11-11
review: needs-review
---

Las facturas muestran los cargos de {brandName}, los pagos y el saldo. Corresponden a un envío o pedido de suministros.

## Pasos
1. Abra **Facturas** y utilice **Número de factura, envío o pedido, código, nombre o teléfono del cliente**.
2. Elija **Buscar** y revise el filtro de estado antes de concluir que no existe factura.
3. Abra el número correspondiente. Compare cliente, almacén y referencia del envío o pedido.
4. Revise líneas, impuestos, totales, pagos y saldo. Distinga los pagos pendientes de los confirmados.
5. Utilice **PDF de la factura** para consultar el documento. Compruebe su número antes de compartirlo mediante su procedimiento habitual.
6. Utilice solamente las acciones ofrecidas; cobros, créditos y reembolsos tienen guías separadas.

## Qué sucede después
Consultar una factura no cobra dinero ni libera paquetes. El saldo y las condiciones del envío determinan el siguiente paso.

## Ejemplo práctico
Busque la factura con el número de envío de Ana y compare cliente, almacén, referencia, flete, suministros, impuestos, créditos, pagos y saldo. Abra el PDF para el documento emitido. Si hubo crédito aprobado después, revise su documento también; la factura original conserva la emisión histórica, no es borrador para reemplazar.

## Si la siguiente acción no está disponible
Transferencia pendiente no equivale a pago confirmado. Factura de cliente y suscripción empresarial son distintas. Para una disputa, identifique línea y corrección antes de pedir crédito. Descargar no cobra ni demuestra entregar mercancía.

## En esta pantalla
1. Importe a acreditar, sin impuesto; 2. Motivo; 3. Solicitar una nota de crédito.

[![Buscar y leer una factura](/help/media/operations-v2/es-invoices.png)](/help/media/operations-v2/es-invoices.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
