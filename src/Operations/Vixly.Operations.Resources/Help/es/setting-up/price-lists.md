---
slug: price-lists
title: Listas de precios y versiones
summary: Las listas proporcionan a su empresa precios de transporte para un servicio, una ruta y, opcionalmente, un cliente concreto.
section: setting-up
order: 80
permissions: [ops.charges.configure]
conditions: []
routes: [/staff/charges]
related: [zones-and-routes, extras-and-item-types, publish-prices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Charges/ChargesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/PriceListPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/PriceVersionFields.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/VersionHistory.razor
updated: 2026-10-25
review: needs-review
---

Las listas proporcionan a {brandName} precios de transporte para un servicio, una ruta y, opcionalmente, un cliente concreto. Cada lista conserva versiones con fecha. Compruebe la moneda y las unidades antes de introducir importes y elija el modo de transporte adecuado.

## Pasos
1. Abra **Precios** y seleccione el modo.
2. Abra una lista existente o elija **Añadir una lista de precios** y seleccione **Servicio**.
3. Revise origen y destino. Complete **Código de cliente (vacío: precios estándar)** solo para una lista específica de un cliente.
4. Introduzca tramos, precios por artículo o cargos terrestres aplicables. Revise mínimos, servicio y consolidación.
5. Establezca **Empieza el**, revise **En uso** y elija **Guardar** para una lista existente o **Añadir una lista de precios** para una nueva.

## Qué ocurre después
Compruebe el historial después de guardar. Una versión iniciada es de solo lectura; cree otra con fecha para los precios posteriores. Puede eliminar una versión programada antes de que empiece. Confirme la fecha antes de utilizar la lista en una cotización. Publicar precios es una decisión distinta de guardarlos.

## Ejemplo práctico
Elija servicio y ruta exactos y tarifa estándar o código de cliente verificado. Añada versión con fecha inicial y campos de cálculo del servicio. Distinga activa y futura. Pruebe cotización de ruta y cliente antes de prometer importe.

## Si la siguiente acción no está disponible
Puede no haber versión válida en la fecha. La tarifa del cliente puede prevalecer sobre estándar. Cambiar una futura no explica el precio actual. Revise ruta, cliente y fecha juntos.

## En esta pantalla
1. Servicio Aéreo estándar; 2. Desde 1; 3. Importe 1.

[![Listas de precios y versiones](/help/media/operations-v2/es-price-lists.png)](/help/media/operations-v2/es-price-lists.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
