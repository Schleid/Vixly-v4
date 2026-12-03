---
slug: employee-discounts
title: Descuentos para empleados
summary: Los empleados reciben un descuento en sus propios envíos, dentro de un tope mensual, dado por un administrador.
section: setting-up
order: 165
permissions: [ops.employee_discounts.manage]
conditions: []
routes: [/staff/settings/employee-discounts]
related: [credit-settings, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/EmployeeDiscountsPage.razor
  - src/Operations/Vixly.Operations.Application/EmployeeDiscounts/OperationsEmployeeDiscounting.cs
updated: 2026-11-05
review: needs-review
---

Los descuentos para empleados permiten a {brandName} dar a sus empleados un descuento en los envíos que hacen para sí mismos. El descuento es sobre el flete y los cargos de la empresa, nunca sobre impuestos, seguro, cargos en destino ni suministros, y se detiene en un tope mensual. Solo la propia cuenta de cliente del empleado, como remitente, lo recibe.

## Pasos
1. Abra **Descuentos para empleados**, marque **Descuentos para empleados activados** y elija **Guardar**.
2. En **Niveles**, agregue un nivel: un **Nombre**, un **Porcentaje** y un tope mensual, y elija **Agregar un nivel**. Cree los niveles que necesite, por ejemplo uno para el personal y otro para los encargados.
3. Pida al empleado el código de su propia cuenta de cliente. En **Empleados**, elija al empleado, escriba **Su código de cliente**, elija el **Nivel** y luego **Dar el nivel**.
4. Para detener un descuento, elija **Quitar** junto al empleado. Para terminar un nivel para todos, elija **Retirar** junto al nivel.

## Qué ocurre después
Desde la próxima factura, los envíos del empleado muestran el descuento en la factura y su PDF. Cuando se usa el tope del mes, el resto va al precio normal hasta el mes siguiente. Un compañero atiende al empleado en el mostrador y cobra su pago: nadie atiende su propia cuenta, y nadie se da ni cambia su propio nivel. Un empleado suspendido o retirado no recibe descuento. Una tarjeta de cliente o un precio especial de la cuenta se aplica en lugar del descuento. El informe **Descuentos para empleados** muestra, por empleado y mes, las facturas con descuento, el descuento dado y el tope.

## Ejemplo práctico
Cree nivel con porcentaje y tope mensual y asigne empleado y cuenta propia. Revise tope restante al cotizar. El beneficio es personal y válido, no lista general para amigos u otras cuentas.

## Si la siguiente acción no está disponible
Nadie se asigna su nivel. El tope puede limitar porcentaje. El descuento no paga ni elimina tasas públicas. Corrija cuenta equivocada sin usar otro cliente.

## En esta pantalla
1. Descuentos para empleados activados; 2. Guardar; 3. Nombre.

[![Descuentos para empleados](/help/media/operations-v2/es-employee-discounts.png)](/help/media/operations-v2/es-employee-discounts.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
