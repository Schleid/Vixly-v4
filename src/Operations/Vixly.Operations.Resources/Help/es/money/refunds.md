---
slug: refunds
title: Reembolsar un pago
summary: Un reembolso devuelve dinero después de un crédito válido en una factura pagada de su empresa.
section: money
order: 40
permissions: [ops.payments.refund]
conditions: []
routes: []
related: [credit-notes-and-voids, invoices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceRefundForm.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/RefundOperationsPayment/RefundOperationsPaymentUseCase.cs
updated: 2026-11-11
review: needs-review
---

Un reembolso devuelve dinero después de un crédito válido en una factura pagada de {brandName}. Una nota de crédito sola no devuelve dinero.

## Pasos
1. Abra la factura y revise sus pagos y notas de crédito aprobadas.
2. Localice el formulario cuando exista saldo reembolsable. Compruebe el máximo mostrado.
3. Elija **Método** e introduzca **Importe** sin superar el saldo reembolsable.
4. Indique **Motivo** y **Referencia** cuando corresponda. Para efectivo, utilice su caja abierta en el almacén de la factura.
5. Revise cliente, método e importe; seleccione **Devolver** únicamente para el reembolso realmente efectuado.
6. Compruebe el registro y el saldo reembolsable restante antes de otra operación.

## Qué sucede después
El reembolso queda vinculado a la factura y a la caja cuando corresponde. No crea una segunda nota de crédito.

## Ejemplo práctico
Una factura de 30 se pagó y después recibió un crédito aprobado de 5. Lo reembolsable es 5, no 30. Abra el formulario, elija un método ofrecido, introduzca como máximo 5 e indique motivo y referencia. Para efectivo, devuelva realmente el dinero desde su caja abierta en el almacén pagador y compruebe el registro.

## Si la siguiente acción no está disponible
Un crédito solo solicitado no crea saldo reembolsable. Reducir una factura antes de pagar puede no generar devolución. Revise reembolsos anteriores antes de reintentar tras interrupción. El registro describe una devolución real; una referencia no envía dinero por banco. Para tarjeta ofrecida, lea el resultado del proveedor.

## En esta pantalla
1. Método Efectivo Transferencia bancaria; 2. Importe; 3. Motivo.

[![Reembolsar un pago](/help/media/operations-v2/es-refunds.png)](/help/media/operations-v2/es-refunds.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
