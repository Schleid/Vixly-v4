---
slug: report-rules
title: Entender las reglas de puntualidad
summary: La configuración define qué cuenta como retraso para su empresa.
section: reports
order: 30
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/reports]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportRulesPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La configuración define qué cuenta como retraso para {brandName}. Son reglas de medición, no un cambio automático de las promesas del envío.

## Pasos
1. Abra **Ajustes de informes** en Configuración.
2. Lea la tolerancia de salida y compárela con la medición de salida real frente a prevista.
3. Revise cada **Servicio** y su objetivo de días después de llegar.
4. Un objetivo vacío deja ese servicio sin medir para ese criterio; no representa un compromiso de cero días.
5. Si se ofrece editar, ajuste tolerancia y objetivos según las definiciones acordadas y elija **Guardar**.
6. Ejecute de nuevo el informe del período deseado e interprete los resultados conforme a esas definiciones.

## Qué sucede después
Cambiar una regla puede cambiar la interpretación de resultados. No registra salidas, libera aduanas ni elimina bloqueos para recoger paquetes.

## Ejemplo práctico
Acuerde tolerancia de horas tras salida prevista y días tras llegada para cada servicio. Introduzca definiciones y guarde si se ofrece. Reabra el informe del mismo período para interpretarlo. Deje objetivo vacío solo si se decide no medirlo.

## Si la siguiente acción no está disponible
Objetivo vacío no promete preparación inmediata. Una regla de informe no cambia salida, aduana ni bloqueo. Para retrasos extraños, investigue fechas y regla antes de modificar.

## En esta pantalla
1. Un tramo va tarde si sale más de estas horas después de la hora prevista; 2. Días tras la llegada; 3. Guardar.

[![Entender las reglas de puntualidad](/help/media/operations-v2/es-report-rules.png)](/help/media/operations-v2/es-report-rules.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
