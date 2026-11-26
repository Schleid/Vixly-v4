---
slug: terms
title: Leer y aceptar los términos de servicio
summary: La página legal muestra términos pendientes para su empresa.
section: team-and-company
order: 80
permissions: [ops.company.view]
conditions: []
routes: [/staff/legal]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/LegalPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsAccountEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La página legal muestra términos pendientes para {brandName}. Solo el propietario puede aceptarlos en nombre de la empresa.

## Pasos
1. Abra **Condiciones de servicio** y revise versión y fecha límite.
2. Lea **Qué cambia** y los documentos incluidos si aparecen.
3. Abra **Leer las condiciones (PDF)** y lea los términos reales antes de decidir.
4. Si prepara la revisión del propietario, comunique versión y plazo; no utilice su cuenta para aceptar.
5. El propietario puede marcar **He leído estas condiciones y las acepto para mi empresa.** y elegir **Aceptar** solo después de decidir aceptar por la empresa.
6. Compruebe el estado legal resultante y si queda alguna aceptación pendiente.

## Qué sucede después
La página puede explicar que vencer el plazo deja el trabajo en solo lectura hasta aceptar. Leer o descargar no equivale a aceptar ni elimina ese requisito.

## Ejemplo práctico
El propietario abre la versión pendiente, lee PDF y documentos y revisa resumen y plazo. Tras decidir por la empresa, marca la aceptación y envía. Reabre para comprobar aceptación o pendientes.

## Si la siguiente acción no está disponible
Leer el PDF o cambiar idioma no acepta. Un compañero puede informar al propietario, no usar su cuenta. Si venció el plazo y quedó solo lectura, complete la aceptación real; cambiar configuración o actualizar no basta.

## En esta pantalla
1. He leído estas condiciones y las acepto para mi empresa.; 2. Aceptar.

[![Leer y aceptar los términos de servicio](/help/media/operations-v2/es-terms.png)](/help/media/operations-v2/es-terms.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
