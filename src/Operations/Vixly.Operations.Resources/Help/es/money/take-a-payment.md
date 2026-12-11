---
slug: take-a-payment
title: Cobrar un pago en caja
summary: Utilice la caja para liquidar una factura de su empresa.
section: money
order: 10
permissions: [ops.payments.take]
conditions: []
routes: [/staff/cashier, /staff/cashier/invoices/{invoiceId:guid}]
related: [cash-drawers, confirm-zelle-and-transfers, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashierInvoicePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCashierEndpoints.cs
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/GetOperationsCashierInvoice/GetOperationsCashierInvoiceUseCase.cs
updated: 2026-11-11
review: needs-review
---

Utilice la caja para liquidar una factura de {brandName}. Un abono a cuenta sigue su propio procedimiento.

## Pasos
1. Abra **Caja**, introduzca los datos del cliente o de la factura y elija **Buscar**.
2. Verifique al cliente y abra **Pagar** junto a la factura correspondiente.
3. Revise el saldo. Elija **Método**, introduzca **Importe** y la referencia cuando corresponda.
4. Para efectivo, utilice su caja abierta en ese almacén e indique el efectivo recibido. Las líneas deben cubrir toda la factura.
5. Si se ofrece tarjeta, procésela al final por el importe restante. Siga las instrucciones de la página de pago o del lector.
6. Elija **Cobrar** para el pago sin tarjeta correspondiente y compruebe el resultado antes del siguiente cliente.

## Qué sucede después
Una transferencia pendiente de confirmación no representa dinero confirmado. Revise el estado y el saldo; registrar el pago por sí solo no garantiza la entrega de paquetes.

## Ejemplo práctico
Para una factura de 30, el cliente puede dar 20 en efectivo y pagar los 10 restantes con otro método ofrecido. Distinga el importe aplicado de los billetes realmente entregados, usados para calcular cambio. Añada la línea y revise lo restante antes de otra. Procese tarjeta al final por el saldo. Compruebe pago registrado y recibo, no solo una página abierta o botón pulsado.

## Si la siguiente acción no está disponible
El efectivo requiere su caja abierta en el almacén pagador. El pago de factura debe cubrir el saldo; los abonos a crédito utilizan su propia caja y pueden ser de otro importe permitido. Zelle y transferencias pueden quedar pendientes. No anuncie fondos confirmados antes del estado correspondiente.

## En esta pantalla
1. Método Efectivo Transferencia bancaria; 2. Importe; 3. Efectivo entregado.

[![Cobrar un pago en caja](/help/media/operations-v2/es-take-a-payment.png)](/help/media/operations-v2/es-take-a-payment.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
