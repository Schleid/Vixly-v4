---
slug: delivery-settings
title: Ajustes de entrega
summary: Los ajustes definen cómo registra su empresa la entrega a domicilio, los comprobantes requeridos y la actuación tras intentos fallidos.
section: setting-up
order: 200
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/delivery]
related: [pickup-settings, payment-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliverySettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DriverNearbySettingsPanel.razor
updated: 2026-12-10
review: needs-review
---

Los ajustes definen cómo registra {brandName} la entrega a domicilio, los comprobantes requeridos y la actuación tras intentos fallidos. Revise el procedimiento de la empresa antes de editar. Estas opciones preparan el trabajo; no crean rutas, asignan conductores ni registran entregas realizadas.

## Pasos
1. Abra **Ajustes de entrega a domicilio** y revise **Cómo registran los repartidores sus paradas**. Lea los métodos antes de seleccionar uno cuando pueda editar.
2. Revise **Prueba en la puerta** y su indicación; seleccione los comprobantes previstos.
3. En **Entregas fallidas**, revise **Intentos antes de desistir** y qué ocurre después de esos intentos.
4. Compruebe **Pago**, incluido **Aceptar pago contra entrega**, y lea la explicación sobre efectivo.
5. Revise **Avisar por correo a los clientes cuando su envío sale a reparto** y elija **Guardar** si aparece el botón.
6. En **Conductor cerca**, marque **Avisar al cliente cuando el conductor esté cerca**, indique los **Minutos antes de la llegada** (2 a 30) y elija **Por correo electrónico**, **Por mensaje de texto** o **Por mensaje de texto y correo electrónico**, luego **Guardar el aviso de conductor cerca**. Se avisa al cliente una vez por parada, para entregas y recogidas, cuando la dirección está en el mapa.

## Qué ocurre después
Lea el resultado y vuelva a abrir el formulario para confirmar las opciones. Un intento y una entrega satisfactoria son resultados distintos. El personal debe registrar el resultado real y sus comprobantes en el proceso de entrega. Seleccionar el cobro en efectivo aquí no recibe dinero ni liquida facturas.

## Ejemplo práctico
Elija teléfono o hoja firmada, pruebas, aviso de salida, efectivo y resultado de visitas fallidas. Revise planificación y pantalla de conductor antes de asignar una ruta real.

## Si la siguiente acción no está disponible
Sin efectivo contra entrega, un impago no se habilita por tener conductor. La firma en papel va en la hoja; la foto necesita teléfono. Defina fallos antes de repetir visitas.

## En esta pantalla
1. En una página del teléfono, sobre la marcha (los repartidores inician sesión); 2. En la hoja de ruta impresa; el personal registra los resultados después; 3. Una firma.

[![Ajustes de entrega](/help/media/operations-v2/es-delivery-settings.png)](/help/media/operations-v2/es-delivery-settings.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
