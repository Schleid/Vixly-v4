---
slug: credit-notes-and-voids
title: Solicitar o decidir un crédito o anulación
summary: Las notas de crédito corrigen cargos en su empresa; la anulación cancela una factura válida.
section: money
order: 60
permissions: [ops.credits.request, ops.credits.approve]
conditions: []
routes: [/staff/invoices/credits]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceRequestForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceCredits.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/CreditRequestsPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Billing/RequestOperationsCredit/RequestOperationsCreditUseCase.cs
updated: 2026-11-11
review: needs-review
---

Las notas de crédito corrigen cargos en {brandName}; la anulación cancela una factura válida. Solicitante y responsable de decidir deben ser distintos.

## Pasos
1. Abra la factura y revise líneas, pagos y solicitudes anteriores.
2. Si aparece el formulario, introduzca el importe antes de impuestos de cada línea afectada y **Motivo**. El motivo aparece en el documento.
3. Elija **Solicitar una nota de crédito**; utilice **Solicitar la anulación de la factura** solo cuando se ofrezca y corresponda la anulación total.
4. Para decidir, abra las solicitudes pendientes y revise factura, importes y explicación. No decida su propia solicitud.
5. Si se ofrecen los controles, elija **Aprobar** o indique **Nota (al rechazar)** y seleccione **Rechazar**.
6. Compruebe el estado final y el documento antes de comunicar la corrección al cliente.

## Qué sucede después
Una solicitud no equivale a aprobación. Un crédito sobre una factura pagada puede dejar un importe que deba reembolsarse por separado.

## Ejemplo práctico
Para corregir una línea cobrada de más, solicite solo su importe restante permitido antes de impuestos y un motivo apropiado para el documento del cliente. Para cancelar toda una factura impagada válida, utilice la anulación ofrecida. Otra persona revisa importe y motivo antes de decidir. Abra el documento y compruebe el saldo; un pago previo puede dejar dinero que devolver.

## Si la siguiente acción no está disponible
No puede decidir su propia solicitud. Pagos, créditos o solicitudes pendientes pueden impedir ciertas anulaciones. No pida otro crédito total para facilitar uno parcial. Explique el rechazo; una solicitud pendiente no tiene el efecto de una corrección aprobada.

## En esta pantalla
1. Motivo; 2. Solicitar una nota de crédito.

[![Solicitar o decidir un crédito o anulación](/help/media/operations-v2/es-credit-notes-and-voids.png)](/help/media/operations-v2/es-credit-notes-and-voids.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
