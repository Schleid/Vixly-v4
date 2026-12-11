---
slug: company-settings
title: Ajustes de la empresa
summary: Los ajustes definen cómo su empresa registra importes, medidas y trabajo diario.
section: setting-up
order: 20
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings]
related: [invoice-settings, payment-settings, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/SettingsPage.razor
updated: 2026-11-04
review: needs-review
---

Los ajustes definen cómo {brandName} registra importes, medidas y trabajo diario. Estos cambios afectan a varias pantallas; compruebe los valores actuales antes de modificarlos. Algunos lectores pueden consultar sin editar; utilice los campos y el botón de guardado que aparezcan disponibles.

## Pasos
1. En la parte Ajustes del menú, abra **Ajustes generales**.
2. Revise **Moneda de facturación**. Lea el aviso: la moneda queda bloqueada cuando existen facturas.
3. Compruebe **Peso**, **Dimensiones** y **Zona horaria** según el trabajo de su empresa.
4. Revise las opciones de cobro en destino, crédito, precios públicos y entrega. Lea los requisitos de acceso antes de cambiarlos.
5. Revise los prefijos en **Numeración**. Si la página permite editar, elija **Guardar**.

## Qué ocurre después
Lea el resultado y vuelva a abrir la página para confirmar los valores guardados. Guardar un ajuste no crea una factura, recibe un paquete ni configura un proveedor de pagos. Utilice las páginas específicas de facturas y pagos para sus reglas detalladas.

## Ejemplo práctico
Elija moneda antes de la primera factura: después no se cambia aquí. Seleccione unidades realmente utilizadas y zona horaria de fechas operativas. Revise por separado recogida, domicilio, crédito y pago en destino; guarde y reabra.

## Si la siguiente acción no está disponible
Cambiar unidades no vuelve a medir la caja. Pagar en destino permite viajar antes de pagar, no envío gratuito. Otra factura o prefijo no desbloquean una moneda bloqueada.

## En esta pantalla
1. Moneda de facturación AED AFN ALL AMD ANG AOA ARS AUD AWG AZN BAM BBD BDT BGN BHD BIF BMD BND BOB BRL BSD BTN ; 2. Peso Kilogramos (kg) Libras (lb); 3. Zona horaria.

[![Ajustes de la empresa](/help/media/operations-v2/es-company-settings.png)](/help/media/operations-v2/es-company-settings.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
