---
slug: audit-and-activity
title: Revisar historial y actividad de acceso
summary: El historial registra cambios de su empresa; la actividad registra sesiones de cuentas.
section: team-and-company
order: 90
permissions: [ops.audit.view]
conditions: []
routes: [/staff/audit, /staff/activity]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/AuditPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/ActivityPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsSettingsEndpoints.cs
updated: 2026-11-11
review: needs-review
---

El historial registra cambios de {brandName}; la actividad registra sesiones de cuentas. Elija la vista que responda a su investigación.

## Pasos
1. Abra **Historial** para investigar un cambio operativo.
2. Elija persona, área y fechas, luego **Buscar**.
3. Lea fecha, autor, cambio y detalles. Utilice páginas anteriores o posteriores cuando corresponda.
4. Abra **Actividad de inicio de sesión** para revisar accesos en lugar de cambios operativos.
5. Filtre el miembro y compare dispositivo, navegador, país, entrada y salida.
6. Conserve la referencia para seguimiento. Una entrada demuestra una acción registrada, no ordena repetirla ni deshacerla.

## Qué sucede después
Estas vistas son de solo lectura. Investigue actividad inesperada por el procedimiento habitual de cuentas; la descripción del navegador sola no demuestra la identidad de una persona.

## Ejemplo práctico
Para un cambio discutido, filtre historial por área, persona y fechas y lea detalles. Para un acceso, utilice actividad del miembro correcto. Conserve hora y referencia exactas para que otro compañero revise el mismo evento.

## Si la siguiente acción no está disponible
Navegador o país no prueban quién usó físicamente la cuenta. Historial operativo y sesiones responden cosas distintas. Estas vistas no deshacen acciones ni cambian seguridad: establezca los hechos antes de corregir por separado.

## En esta pantalla
1. Área; 2. Desde; 3. Hasta.

[![Revisar historial y actividad de acceso](/help/media/operations-v2/es-audit-and-activity.png)](/help/media/operations-v2/es-audit-and-activity.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
