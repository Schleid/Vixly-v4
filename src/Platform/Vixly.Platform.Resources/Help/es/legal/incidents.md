---
slug: incidents
title: Registrar un incidente de seguridad
summary: Abra un incidente, siga sus plazos, avise a las empresas afectadas y guarde las pruebas.
section: legal
order: 60
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/incidents, /legal/incidents/{IncidentId:guid}]
related: [service-providers, data-requests]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/IncidentsView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/IncidentView.razor
updated: 2026-12-03
review: needs-review
---

Cuando algo pudo exponer datos personales, abra **Legal y cumplimiento** y luego **Incidentes**, y regístrelo de inmediato. El expediente muestra dos plazos calculados desde que se descubrió el incidente: cuándo avisar a las empresas (el acuerdo de tratamiento de datos dice sin demora indebida, en 72 horas si es posible) y cuándo puede ser necesario avisar a las autoridades. Ambos periodos vienen de **Plazos legales** y quedan fijos en el incidente una vez abierto.

## Pasos
1. En **Abrir un incidente**, indique **Descubierto (UTC)**, un título corto, lo que pasó y los datos afectados, luego seleccione **Abrir un incidente** y confirme con su segundo factor.
2. En la página del incidente, revise **Avisar a las empresas antes del** y **Avisar a las autoridades antes del**.
3. Para cada empresa afectada, escriba su **Código de la empresa** y seleccione **Añadir la empresa**.
4. Redacte el **Texto del aviso** y seleccione **Avisar a las empresas**. Cada empresa aún no avisada recibe un correo a su propietario con su texto, y el expediente guarda el texto exacto y la hora de cada una. Una empresa nunca se avisa dos veces.
5. Use **Añadir al expediente** para notas, una **Decisión** o una **Prueba** con un archivo. Elija **Cerrado** cuando termine el incidente; reábralo si queda trabajo.

## Conviene saber
Abrir, cambiar y cerrar un incidente requiere el derecho de registrar el trabajo de cumplimiento. Las líneas se añaden y nunca se cambian. El aviso a las autoridades se hace fuera de Vixly; anote cuándo y cómo en una nota.
