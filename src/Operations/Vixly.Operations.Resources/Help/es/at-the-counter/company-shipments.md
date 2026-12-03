---
slug: company-shipments
title: Envíos de la empresa
summary: Un envío que la empresa hace para sí misma se cotiza y luego otra persona lo salda como uso interno.
section: at-the-counter
order: 40
permissions: [ops.company_shipments.send, ops.company_shipments.approve]
conditions: []
routes: []
related: []
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Counter/FindOperationsCounterCustomers/FindOperationsCounterCustomersUseCase.cs
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/CreditRequestsPage.razor
updated: 2026-11-08
review: needs-review
---

Un envío de la empresa es uno que {brandName} hace para sí misma, por ejemplo equipo para un hub. Sale de la cuenta de la propia empresa, nunca de la de una persona, y nadie recibe la factura. Se cotiza como cualquier envío, porque la aduana y la factura comercial necesitan valores reales, y luego se salda por completo como uso interno. Otra persona, que aprueba el uso interno para toda la empresa, decide.

## Pasos
1. En **Entrega en mostrador**, escriba el número de teléfono de la propia empresa, el de **Empresa** → **Perfil**, y elija **Buscar**. Se abre la cuenta de la propia empresa, marcada **Envío de la empresa**. Solo quienes pueden hacer envíos de la empresa la encuentran así; para los demás, el número encuentra clientes como siempre.
2. Cree el envío como siempre: destino, destinatario (quien lo recibe), servicio, y luego pese y mida cada paquete.
3. Cuando el envío esté finalizado, escriba el motivo en **Uso interno** y elija **Pedir el uso interno**.
4. El aprobador abre **Créditos por aprobar** y lo aprueba o lo rechaza. Nadie aprueba un envío de la empresa que creó o pidió.

## Qué ocurre después
Si el teléfono de la empresa cambia, el número nuevo funciona en cuanto alguien abre **Empresa** → **Perfil**.

Hasta que se aprueba, el envío espera como uno impago y no se puede consolidar. Una vez aprobado, no se debe nada: recibe su número de seguimiento y avanza como un envío pagado. Los envíos de la empresa quedan fuera de las ventas y aparecen en el informe **Envíos de la empresa**, con su costo de transporte, y cuentan en los envíos del plan cada mes.

## Ejemplo práctico
Use la cuenta cliente propia de empresa para sus bienes. Registre y cotice cajas y solicite aprobación separada de uso empresarial. Compruebe aprobación antes de considerarlo autorizado.

## Si la siguiente acción no está disponible
Uso empresarial no es envío a cero ni elude inspección. Enviar y aprobar son distintos. Esperar no autoriza despacho; la cuenta personal de un empleado no crea ese envío.

## En esta pantalla
1. Peso (lb); 2. Contenido; 3. Valor (USD).

[![Envíos de la empresa](/help/media/operations-v2/es-company-shipments.png)](/help/media/operations-v2/es-company-shipments.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
