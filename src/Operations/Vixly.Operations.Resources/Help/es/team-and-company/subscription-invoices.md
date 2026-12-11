---
slug: subscription-invoices
title: Leer las facturas de su suscripción
summary: La facturación de suscripción corresponde a la cuenta de servicio de su empresa.
section: team-and-company
order: 70
permissions: [ops.company.view]
conditions: []
routes: []
related: [plan-shipments, licences-and-devices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/BillingPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCompanyEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La facturación de suscripción corresponde a la cuenta de servicio de {brandName}. Es distinta de las facturas emitidas a clientes de envíos.

## Pasos
1. Abra **Facturación** desde el área de empresa.
2. Revise plan, período, renovación o fin y uso de licencias.
3. Busque el número en **Facturas**. Compare emisión, vencimiento, total y saldo.
4. Abra el documento ofrecido y compruebe el período facturado.
5. Utilice **Pagar en línea** solo para un pago previsto y ofrecido. Revise los detalles externos antes de pagar. La página de pago se abre sola; si no, seleccione **Continuar al pago**.
6. Vuelva para comprobar el estado registrado; abrir la página de pago no liquida la factura.

## Qué sucede después
Las facturas vencidas de suscripción y los saldos de envíos de clientes son obligaciones distintas. No utilice la caja de clientes para pagar la suscripción empresarial.

## Ejemplo práctico
Busque la factura de suscripción del período correcto y compare número, fechas, total y saldo. Distinga plan/licencias de cargos a clientes. Para pagar, revise destino e importe en línea, complete el procedimiento y vuelva a comprobar el estado.

## Si la siguiente acción no está disponible
Abrir una página no confirma pago. La factura de envío del cliente va a su caja; la suscripción está aquí. No use ese número como factura de cliente ni registre efectivo ajeno para borrar el saldo.

## En esta pantalla
1. Pagar en línea.

[![Leer las facturas de su suscripción](/help/media/operations-v2/es-subscription-invoices.png)](/help/media/operations-v2/es-subscription-invoices.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
