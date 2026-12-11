---
slug: bundle-settings
title: Ajustes de agrupaciones
summary: Los ajustes definen las opciones que utiliza su empresa para preparar carga agrupada.
section: setting-up
order: 170
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/bundles]
related: [company-settings, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/BundleSettingsPage.razor
updated: 2026-10-25
review: needs-review
---

Los ajustes definen las opciones que utiliza {brandName} para preparar carga agrupada. Revise nombres y método con el equipo de preparación y expedición. Son opciones generales de empresa, no una orden para cargar un envío concreto o cerrar una agrupación existente.

## Pasos
1. Abra **Ajustes de consolidados** y revise el formulario antes de editar.
2. Compruebe **Tipos de consolidado**. Mantenga las entradas de acuerdo con los tipos físicos utilizados y siga el formato indicado.
3. En **Cuando un consolidado alcanza su objetivo**, lea las reglas de destino y seleccione la prevista si puede editar.
4. En **Envíos consolidados**, revise los métodos y sus indicaciones antes de elegir el de la empresa.
5. Elija **Guardar** si aparece y compruebe el resultado antes de salir.

## Qué ocurre después
Vuelva a abrir la página para confirmar los valores. Cambiar estos ajustes no coloca paquetes en agrupaciones, los reembala ni despacha carga. Esas tareas se realizan en sus pantallas operativas. Si el formulario es de solo lectura, consulte las opciones actuales sin esperar que guarde una modificación.

## Ejemplo práctico
Defina tipos con nombres de unidades físicas y el tratamiento del objetivo alcanzado. Revise mantener juntos o reembalar envíos consolidados. Guarde antes del siguiente lote y revise opciones.

## Si la siguiente acción no está disponible
El objetivo no es peso bruto real. La configuración no reabre lotes ni mueve paquetes. Quitar tipos deja sin tipo los nuevos, no borra unidades ya embaladas.

## En esta pantalla
1. Tipos de consolidado; 2. Avisar y aceptar el paquete; 3. Rechazar el paquete.

[![Ajustes de agrupaciones](/help/media/operations-v2/es-bundle-settings.png)](/help/media/operations-v2/es-bundle-settings.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
