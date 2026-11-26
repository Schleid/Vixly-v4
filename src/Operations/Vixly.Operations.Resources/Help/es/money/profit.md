---
slug: profit
title: Revisar el beneficio por envío
summary: La vista compara ingresos y costes asignados a los envíos de su empresa.
section: money
order: 110
permissions: [ops.costs.view]
conditions: []
routes: [/staff/profit]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Payables/ProfitPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Payables/GetOperationsProfit/GetOperationsProfitUseCase.cs
updated: 2026-11-11
review: needs-review
---

La vista compara ingresos y costes asignados a los envíos de {brandName}. Los costes estimados del transportista pueden cambiar al recibir las facturas reales.

## Pasos
1. Abra **Ganancia por envío** y elija el período de facturación con **Desde** y **Hasta**.
2. Elija **Mostrar** para cargar el período.
3. Compare ingresos, coste de transporte, otros costes directos, beneficio y margen. Lea las indicaciones de estimación o de envío sin despachar.
4. Abra el número de envío para investigar el registro en lugar de interpretar un total aislado.
5. Revise totales y distinga costes faltantes de costes cero confirmados. Los ingresos excluyen impuestos de venta y derechos o impuestos gubernamentales.
6. Elija **Descargar CSV** para exportar el mismo período. Compruebe las fechas antes de utilizar la copia en otro lugar.

## Qué sucede después
La vista muestra un cálculo; no corrige facturas de proveedores ni cargos del envío. Corrija los registros de origen mediante sus procedimientos habituales.

## Ejemplo práctico
En el período facturado elegido, un envío tiene ingreso 30, transporte 12 y otros costes directos 3: beneficio 15 antes de gastos generales ajenos. Lea avisos de estimación o de envío sin salir. Tras asignar la factura real del transportista, compare coste y margen en el mismo período y referencia.

## Si la siguiente acción no está disponible
Una tarifa faltante no significa transporte gratuito. El ingreso excluye impuestos de venta e importes cobrados por las autoridades. Compare períodos iguales en exportaciones. Corrija facturas o asignaciones de origen en lugar de intentar sobrescribir un beneficio calculado.

## En esta pantalla
1. Desde; 2. Hasta; 3. Mostrar.

[![Revisar el beneficio por envío](/help/media/operations-v2/es-profit.png)](/help/media/operations-v2/es-profit.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
