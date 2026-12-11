---
slug: reports
title: Ejecutar y exportar un informe
summary: Los informes resumen actividad y resultados de su empresa.
section: reports
order: 10
permissions: [ops.reports.operations, ops.reports.finance]
conditions: []
routes: [/staff/reports, /staff/reports/{key}]
related: [scheduled-reports, report-rules, profit]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Reports/ReportPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsReportEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Los informes resumen actividad y resultados de {brandName}. Los informes y columnas financieras disponibles dependen del trabajo que puede consultar.

## Pasos
1. Abra **Informes** y elija el informe adecuado.
2. Lea su descripción antes de comparar cifras de informes distintos.
3. Seleccione fechas, agrupación, dimensión, almacén o días ofrecidos para ese informe.
4. Elija **Mostrar** y revise filtros, filas, totales y comparación anterior cuando exista.
5. Lea cualquier aviso de resultado truncado antes de considerar completa la lista.
6. Utilice la exportación CSV, hoja de cálculo o PDF ofrecida. Compruebe sus filtros antes de compartir mediante el procedimiento empresarial.

## Qué sucede después
Los informes leen registros sin corregirlos. Investigue cifras inesperadas en el procedimiento de origen y distinga cantidades operativas de importes financieros.

## Ejemplo práctico
Para comparar MIA y PAP en un mes, elija informe operativo, período y agrupación por almacén ofrecida. Aplique, lea columnas y totales y exporte el mismo resultado. Para investigar una cifra, vuelva a registros. Columnas e informes financieros pueden variar según lector.

## Si la siguiente acción no está disponible
Gráfico, total agrupado y detalle exportado pueden resumir distinto. Lea avisos de truncado. Compare fechas y agrupaciones iguales; una columna financiera ausente no significa ingreso cero. El informe no corrige fuentes.

## En esta pantalla
1. Desde; 2. Hasta; 3. Filas Período Almacén.

[![Ejecutar y exportar un informe](/help/media/operations-v2/es-reports.png)](/help/media/operations-v2/es-reports.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
