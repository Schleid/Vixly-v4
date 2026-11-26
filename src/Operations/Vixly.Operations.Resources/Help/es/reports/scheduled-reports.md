---
slug: scheduled-reports
title: Programar un informe por correo
summary: Una programación envía exportaciones recurrentes al personal seleccionado de su empresa.
section: reports
order: 20
permissions: [ops.reports.operations, ops.reports.finance]
conditions: []
routes: []
related: [reports]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportScheduleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportSchedulesPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Una programación envía exportaciones recurrentes al personal seleccionado de {brandName}. Revise destinatarios y filtros antes de repetir envíos.

## Pasos
1. Ejecute el informe y establezca los filtros para futuras exportaciones.
2. Despliegue **Enviar este informe con regularidad** en su página.
3. Elija **Frecuencia** y **Archivo**. El período es el día, semana o mes recién terminado, no fechas históricas congeladas.
4. En **Enviar a**, seleccione las personas correctas. Verifique cada destinatario.
5. Elija **Programar** y revise la programación en la lista.
6. Compruebe próxima ejecución y último envío. Utilice **Detener** cuando ya no quiera correos recurrentes.

## Qué sucede después
Cada destinatario recibe solo lo permitido por su acceso actual. Guardar la programación no demuestra que el primer correo ya se entregó.

## Ejemplo práctico
Tras ejecutar informe y filtros correctos, abra programación. Elija frecuencia, archivo y personas concretas. Guarde y revise próxima ejecución y último envío. El período sigue día, semana o mes terminado; no conserva fechas antiguas para siempre.

## Si la siguiente acción no está disponible
Cada destinatario recibe según acceso actual. No añada personas ajenas para eludir restricciones. Revise programaciones existentes antes de duplicar. Detenga la anterior mediante su acción: otra copia no la sustituye.

## En esta pantalla
1. Frecuencia Cada mañana (el día anterior) Cada lunes (la semana pasada) El día 1 (el mes pasado); 2. Archivo CSV Excel; 3. Ana Pierre.

[![Programar un informe por correo](/help/media/operations-v2/es-scheduled-reports.png)](/help/media/operations-v2/es-scheduled-reports.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
