---
slug: credit-settings
title: Ajustes de cuentas de crédito
summary: Los ajustes definen las opciones comunes cuando su empresa ofrece crédito.
section: setting-up
order: 160
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/credit]
related: [company-settings, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/SettingsPage.razor
updated: 2026-11-11
review: needs-review
---

Los ajustes definen las opciones comunes cuando {brandName} ofrece crédito. Son distintos del límite o saldo pendiente de un cliente concreto. Revise las opciones antes de modificarlas, especialmente los plazos de pago y la regla cuando un cliente superaría un límite.

## Pasos
1. Abra **Ajustes de crédito** desde la navegación.
2. Lea cualquier aviso de crédito desactivado. La activación general se revisa en los ajustes de empresa.
3. Revise **Plazo (días)** para el plazo predeterminado.
4. En **Cuando un cargo supera el límite**, lea cada regla y seleccione la prevista si puede editar.
5. Revise **Avisar cada mes a los clientes que su estado de cuenta está listo**.
6. En **Intereses sobre montos vencidos**, marque **Cobrar intereses sobre montos vencidos** solo si su empresa cobra intereses, luego escriba la **Tasa mensual (%)** y, si lo desea, un interés mínimo. Elija **Guardar** cuando aparezca el botón y lea el resultado.

## Intereses
Los intereses se calculan día por día sobre lo vencido, sin período de gracia, y se cobran el día 1 por el mes anterior, como una factura propia en la cuenta. Solo pagan intereses los clientes que firmaron condiciones con una tasa: cambiar la tasa aquí se aplica a las condiciones firmadas desde ahora, nunca a una cuenta ya firmada. Verifique las tasas permitidas donde opera.

## Qué ocurre después
Vuelva a abrir la página para confirmar las opciones guardadas. Estas reglas no conceden crédito automáticamente a todos los clientes ni cambian un límite individual. Revise por separado el crédito del cliente correspondiente. Un formulario de solo lectura permite consultar sin modificar; la ausencia del botón de guardado no significa que la consulta haya fallado.

## Ejemplo práctico
Elija plazo predeterminado y tratamiento de excesos. Revise extractos e intereses si se usan y guarde. Compare cuenta activa firmada y pendiente o excedida antes de prometer crédito general.

## Si la siguiente acción no está disponible
La configuración no abre ni firma cuentas. Plazo general y condiciones firmadas difieren. Esperar exceso no aprueba; subir límite no paga vencido.

## En esta pantalla
1. Plazo (días); 2. Rechazarlo; 3. Tasa mensual (%).

[![Ajustes de cuentas de crédito](/help/media/operations-v2/es-credit-settings.png)](/help/media/operations-v2/es-credit-settings.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
