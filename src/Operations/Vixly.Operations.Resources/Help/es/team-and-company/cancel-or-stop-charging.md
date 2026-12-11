---
slug: cancel-or-stop-charging
title: Cancelar su suscripción o detener el cobro automático
summary: Cancele al final del período, mantenga su suscripción, desactive el cobro automático o quite una tarjeta guardada.
section: team-and-company
order: 71
permissions: []
conditions: [owner_or_admin]
routes: []
related: [billing-plan-and-licences, subscription-invoices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/SubscriptionControls.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsPlanEndpoints.cs
updated: 2026-12-03
review: ok
---

Abra **Empresa** y luego **Facturación, plan y licencias**. La parte **Cancelación y pago** permite al propietario de {brandName} terminar la suscripción o cambiar cómo se pagan las facturas, sin escribir a nadie. Los administradores ven la misma parte, en solo lectura. Cada acción pide el código de autenticación del propietario (o su contraseña, si la empresa no exige uno).

## Cancelar al final del período
1. Abra **Cancelar al final del período** y lea lo que ocurre: la suscripción sigue activa hasta la fecha indicada y luego termina, y no se cobra nada más después de esa fecha.
2. Diga por qué se va si lo desea; es opcional.
3. Escriba su código y seleccione **Cancelar al final del período**.

Hasta esa fecha todo sigue funcionando. Si cambia de opinión, seleccione **Mantener mi suscripción** con su código y se renovará como antes.

Durante una prueba el botón dice **Cancelar la prueba ahora**: la prueba termina de inmediato y no se cobra nada. Su espacio se cierra entonces; exporte antes lo que necesite.

Sus datos siguen disponibles como indican las condiciones: después de terminar la cuenta puede pedir una exportación dentro de 30 días.

## Cobro automático
**Cobro automático** indica si la tarjeta guardada se cobra cuando vence una factura, y desde cuándo lo aceptó.
- Para detenerlo, escriba su código y seleccione **Desactivar el cobro automático**. Cada factura se paga entonces con **Pagar en línea**.
- Para activarlo de nuevo, pague una factura en línea y acepte el cobro automático en la página de pago.

## Tarjetas guardadas
**Tarjetas guardadas** muestra cada tarjeta con su marca, sus cuatro últimos dígitos y su vencimiento; la tarjeta que se cobra primero está marcada. Para quitar una, escriba su código y seleccione **Quitar** junto a ella. Si el cobro automático está activo y no queda ninguna tarjeta, la siguiente factura espera **Pagar en línea**.

## Conviene saber
- {brandName} nunca guarda los números de tarjeta: los guarda el proveedor de pagos.
- Los reembolsos siguen sus condiciones del servicio.
- Un cambio de plan programado para la renovación se anula con esa renovación si la suscripción termina.
