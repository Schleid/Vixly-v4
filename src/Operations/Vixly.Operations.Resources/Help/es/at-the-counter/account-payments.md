---
slug: account-payments
title: Recibir un pago en una cuenta de crédito
summary: Un cliente con cuenta de crédito paga el monto que quiera en la cuenta: primero se pagan los cargos más antiguos, y el cliente recibe un recibo.
section: at-the-counter
order: 50
permissions: [ops.payments.take]
conditions: []
routes: []
related: [credit-settings, payment-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/AccountPaymentDeskPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Cashier/AccountPaymentPage.razor
  - src/Operations/Vixly.Operations.Domain/Billing/OperationsAccountPayment.cs
updated: 2026-11-11
review: needs-review
---

Un cliente con cuenta de crédito en {brandName} no paga cada factura. Las facturas se cargan a la cuenta, y el cliente paga la cuenta: cualquier monto, en cualquier momento, con una o varias formas de pago. Usted nunca elige qué facturas se pagan.

## Pasos
1. Abra **Caja** y busque al cliente. Cuando tiene cuenta de crédito, la página muestra el saldo de la cuenta con **Recibir un pago**. También puede empezar desde la página de la cuenta de crédito del cliente.
2. Lea el **Saldo**, lo vencido y lo que sigue disponible.
3. Escriba el monto, o use un botón para poner todo el saldo o solo lo vencido. Se acepta cualquier monto hasta el saldo.
4. Elija cómo paga el cliente: efectivo (indique lo entregado para ver el cambio), cheque, Zelle, transferencia o las formas de pago propias de su empresa. Agregue una línea para cada una si el cliente paga de varias formas.
5. Si cobra en más de un lugar, elija dónde en **Recibido en**. El efectivo entra en su caja abierta en ese lugar.
6. Elija **Recibir el pago**. Se abre el recibo; **Imprimir el recibo** le da una copia al cliente.

## A dónde va el dinero
El pago cubre primero los intereses, si su empresa los cobra, y luego los cargos con el vencimiento más antiguo. El último puede pagarse en parte. El recibo muestra cada factura pagada, lo que se le aplicó y lo que queda, con el saldo antes y después.

## Bueno saber
- Una factura cargada a la cuenta muestra **Cargado a la cuenta** y no tiene botón de pago propio.
- Zelle y las transferencias esperan en **Pagos por verificar** hasta que otra persona confirme que llegó el dinero. Confirmar una línea del pago la confirma en cada factura pagada.
- El cliente recibe el recibo por correo, en su idioma.
- Los clientes también pueden pagar su cuenta en el portal, con tarjeta, Zelle o transferencia, según lo que su empresa ofrezca allí. Esos pagos aparecen en la misma lista, con sus recibos.
- Por ahora se rechaza un pago mayor que el saldo: cobre lo que se debe.
- El pago con tarjeta en la cuenta aún no está disponible en la caja.
- La página de la cuenta muestra los últimos pagos; cada uno abre su recibo. El estado de cuenta mensual muestra los pagos recibidos ese mes.
- Solo quienes cobran ven **Recibir un pago**.

## Ejemplo práctico
Con saldo 100 y abono 30, registre 30 en cuenta con sus líneas. Revise el recibo de asignación sin escoger un envío. Una transferencia pendiente puede afectar varias facturas: revise recibo y confirmación juntos.

## Si la siguiente acción no está disponible
Una factura cargada no se paga otra vez individualmente. Un importe superior al saldo se rechaza. Tarjetas del portal y métodos actuales de caja de cuentas son distintos.

## En esta pantalla
1. Método Efectivo Transferencia bancaria; 2. Importe; 3. Efectivo entregado.

[![Recibir un pago en una cuenta de crédito](/help/media/operations-v2/es-account-payments.png)](/help/media/operations-v2/es-account-payments.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
