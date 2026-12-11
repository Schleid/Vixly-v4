---
slug: cash-drawers
title: Abrir y cerrar su caja de efectivo
summary: La caja registra el efectivo que maneja en un almacén para su empresa.
section: money
order: 20
permissions: [ops.payments.take]
conditions: []
routes: [/staff/cashier/drawers, /staff/cashier/drawers/{drawerId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashDrawersPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashDrawerPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/CloseOperationsCashDrawer/CloseOperationsCashDrawerUseCase.cs
updated: 2026-11-11
review: needs-review
---

La caja registra el efectivo que maneja en un almacén para {brandName}. Cuente el dinero real al abrir y cerrar.

## Pasos
1. Abra **Cajas** desde la caja.
2. En **Abrir mi caja**, elija **Almacén**, introduzca **Fondo inicial** y seleccione **Abrir**.
3. Utilice su propia caja abierta para cobros y devoluciones de efectivo en ese almacén.
4. Abra su registro y compare **Entradas**, **Salidas (reembolsos)** y **Efectivo esperado** con las operaciones.
5. Al terminar, cuente el efectivo e introduzca **Contado**. Explique cualquier diferencia en **Nota (obligatoria si no coincide)**.
6. Elija **Cerrar** y revise **Diferencia**. No cambie el recuento para ocultar diferencias.

## Qué sucede después
El cierre registra el importe contado y la diferencia. Una caja cerrada no sirve como caja abierta para la siguiente operación.

## Ejemplo práctico
Abra con 20 reales, reciba 30 en cobros de efectivo registrados y devuelva 5 en efectivo. Lo esperado será 45. Cuente billetes y monedas independientemente. Si cuenta 43, introduzca 43 y explique el faltante de 2; no escriba 45 para cuadrar. Revise entradas, salidas, contado y diferencia en la caja cerrada.

## Si la siguiente acción no está disponible
La caja pertenece a la persona y almacén mostrados. Ver la de otro empleado no la convierte en suya para cerrar. Tarjetas y transferencias no son efectivo. Sacar un reembolso de otra caja crea una diferencia real aunque la factura sea correcta. Explique faltantes con hechos comprobables.

## En esta pantalla
1. Contado; 2. Nota (obligatoria si no coincide); 3. Cerrar.

[![Abrir y cerrar su caja de efectivo](/help/media/operations-v2/es-cash-drawers.png)](/help/media/operations-v2/es-cash-drawers.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
