---
slug: trial-emails
title: Recibir los correos sobre las pruebas
summary: Elija el resumen semanal y las alertas sobre las empresas en prueba, y configure cuándo se envían.
section: insights
order: 20
permissions: [platform.usage.view]
conditions: []
routes: [/usage/settings]
related: [usage-counts]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Account/MyUsageAlerts.razor
  - src/Platform/Vixly.Platform.Web/Features/Usage/UsageAlertSettingsPanel.razor
  - src/Platform/Vixly.Platform.Web/Components/Pages/TrialEmailsSettingsPage.razor
  - src/Platform/Vixly.Platform.Application/Usage/PlatformUsageAlertClock.cs
updated: 2026-12-10
review: needs-review
---

El personal que tiene el derecho **Ver los recuentos de uso** puede elegir recibir correos sobre las empresas en prueba. Abra **Mi cuenta** y seleccione **Recibir los correos sobre las pruebas**; seleccione **Dejar de recibir los correos sobre las pruebas** para detenerlos. Nadie los recibe sin haberlos elegido.

- Un resumen semanal el lunes por la mañana lista cada empresa en prueba con sus cifras de los últimos 7 días; las que requieren atención van primero.
- **Prueba que se enfría**: ningún miembro del personal de la empresa ha entrado desde hace un número de días.
- **Prueba que termina pronto**: un número de días antes del fin de la prueba, indicando si hay una tarjeta guardada para el cobro automático.
- **Prueba que despega**: la empresa hizo su primer envío, o alcanzó un número de clientes.

Cada correo se envía una sola vez por empresa y prueba, solo contiene cifras y enlaza a la página Uso filtrada por la empresa. Quien tiene el derecho de activar el recuento de clientes configura los correos en los ajustes, **Correos sobre las pruebas**: cada uno puede desactivarse, los números de días y de clientes cambiarse, y la hora y la zona horaria del resumen elegirse; luego seleccione **Guardar los correos sobre las pruebas**.

## Quién los recibe
Quienes tienen el derecho **Ver los recuentos de uso** y los eligieron. La configuración la cambian quienes pueden activar el recuento de clientes.
