---
slug: confirm-zelle-and-transfers
title: Confirmar pagos Zelle y transferencias
summary: La lista de verificación permite confirmar si los fondos llegaron realmente a su empresa.
section: money
order: 30
permissions: [ops.payments.confirm]
conditions: []
routes: [/staff/cashier/verify]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/VerifyPaymentsPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/ListOperationsPaymentsToVerify/ListOperationsPaymentsToVerifyUseCase.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCashierEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La lista de verificación permite confirmar si los fondos llegaron realmente a {brandName}. La declaración del cliente no basta.

## Pasos
1. Abra **Pagos por verificar** e identifique el pago y la factura.
2. Compare método, importe y referencia con las operaciones reales del banco o Zelle.
3. Revise cada línea pendiente por separado. Una captura o un número de confirmación por sí solo no demuestra la recepción.
4. Introduzca **Referencia bancaria, o por qué no llegó** con la referencia bancaria o una explicación clara de por qué no llegaron los fondos.
5. Elija **Recibido** solamente tras comprobarlos; utilice **No recibido** cuando esa sea la conclusión correcta.
6. Lea el estado actualizado antes de comunicar a un compañero que se confirmó el pago.

## Qué sucede después
La decisión actualiza el pago pendiente. Otros importes impagados o bloqueos aún pueden impedir la entrega de los paquetes.

## Ejemplo práctico
El cliente declara una transferencia de 30 con referencia DEMO-REFERENCE. Compare cuenta receptora, importe real y movimiento bancario con esa línea. Registre referencia o motivo del rechazo y elija recibido o no recibido. Compruebe después el saldo. En un pago mixto, verifique la transferencia pendiente, no el efectivo ya confirmado.

## Si la siguiente acción no está disponible
Una captura o notificación del cliente es apoyo, no prueba de fondos utilizables recibidos. No recibido vuelve a dejar adeudado el importe y puede avisar al cliente. No confirme para desbloquear un envío ni repita porque un compañero no actualizó su página.

## En esta pantalla
1. Referencia bancaria, o por qué no llegó; 2. Recibido; 3. No recibido.

[![Confirmar pagos Zelle y transferencias](/help/media/operations-v2/es-confirm-zelle-and-transfers.png)](/help/media/operations-v2/es-confirm-zelle-and-transfers.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
