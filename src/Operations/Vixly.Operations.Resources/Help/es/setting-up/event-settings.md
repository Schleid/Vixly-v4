---
slug: event-settings
title: Causas de eventos y notificaciones
summary: Los ajustes proporcionan a su empresa causas coherentes para retrasos e incidencias y opciones de notificación.
section: setting-up
order: 180
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/events]
related: [company-settings, pickup-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Events/EventSettingsPage.razor
updated: 2026-12-02
review: needs-review
---

Los ajustes proporcionan a {brandName} causas coherentes para retrasos e incidencias y opciones de notificación. Revise los textos para clientes antes de cambiar una causa. Configurar un motivo lo hace disponible para el trabajo posterior; no registra un evento en ningún envío.

## Pasos
1. Abra **Ajustes de eventos** y revise las notificaciones actuales.
2. Compruebe **Avisar por correo a los clientes de retrasos e incidencias (un correo por envío)** y **Enviar un correo a los clientes cuando un envío está listo para recoger** cuando pueda editar. Si su plan incluye la recogida a domicilio, el grupo **Correos de la recogida a domicilio** tiene un interruptor por correo: en camino, recogida, fallida y recibida.
3. Revise las causas estándar de cada tipo. Mantenga seleccionadas las que debe utilizar el personal.
4. En **Causas propias de la empresa**, revise las causas personalizadas y su activación.
5. Si aparece **Añadir una causa**, seleccione el tipo de evento, complete los textos localizados y añada la causa. Utilice **Guardar** para modificar un formulario existente.

## Qué ocurre después
Vuelva a abrir la página y confirme causas y notificaciones. Revise todos los idiomas para que los clientes reciban textos comprensibles. Desactivar una causa no registra un nuevo evento operativo. El personal debe seleccionar el motivo correspondiente cuando registre un retraso o incidencia real de un envío.

## Ejemplo práctico
Configure motivos reales con palabras apropiadas. Revise por separado correos, incluido listo para recoger si se ofrece. Guarde y examine elección y evento del cliente.

## Si la siguiente acción no está disponible
Configurar aviso no registra evento. Aviso de recogida no es recibo de entrega. Mantenga detalles internos en sus campos y no anuncie entregas ficticias.

## En esta pantalla
1. Avisar por correo a los clientes de retrasos e incidencias (un correo por envío); 2. Enviar un correo a los clientes cuando un envío está listo para recoger; 3. Mal tiempo.

[![Causas de eventos y notificaciones](/help/media/operations-v2/es-event-settings.png)](/help/media/operations-v2/es-event-settings.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
