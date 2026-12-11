---
slug: forwarding-from-a-hub
title: Reenviar desde un hub
summary: En el hub, un consolidado de hub se abre y se clasifica, y lo que sigue espera en Por reenviar.
section: at-destination
order: 10
permissions: [ops.bundles.manage, ops.bundles.fill, ops.arrivals.receive]
conditions: []
routes: [/staff/forward]
related: [hub-bundles]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/ForwardPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
updated: 2026-11-05
review: needs-review
---

En un hub de {brandName}, un consolidado de hub se abre y se clasifica. Un paquete para el hub llega como siempre. Un paquete para una ciudad y un consolidado cerrado para una ciudad están en tránsito en el hub, y esperan en **Por reenviar** hasta que siguen. Un paquete solo sigue dentro de un consolidado, aunque vaya solo, para que cada tramo tenga un escaneo y un peso.

## Pasos
1. En **Llegadas**, abra el despacho y escanee el consolidado de hub. Se recibe y se abre.
2. Escanee cada consolidado y cada paquete que sale de él. La página indica si llegó, si sigue hacia su ciudad o si es un consolidado cerrado que sigue.
3. Un consolidado de dentro para el propio hub se abre como cualquier consolidado que termina aquí: escanee sus paquetes.
4. Elija **Terminar la recepción** cuando todo esté escaneado. Un consolidado o paquete no escaneado queda como faltante.
5. En **Por reenviar**, revise lo que espera para cada ciudad. Para los paquetes, empiece un consolidado para la ciudad, escanéelos en él y ciérrelo.
6. Ponga los consolidados de la ciudad en un despacho hacia esa ciudad en **Despachos**.

## Qué ocurre después
El cliente ve el paquete en tránsito en el hub y luego llegado y listo en la ciudad. Un paquete retenido por la aduana o en espera queda en **Por reenviar** hasta que se libera.

## Ejemplo práctico
Tras recibir la unidad, abra y separe lo que termina allí de lo que continúa. En reenvío identifique destino y siguiente acción válida. Compruebe contenido y ubicación antes del traspaso.

## Si la siguiente acción no está disponible
Cambiar el centro que sirve destino no mueve carga en tránsito. El despacho inicial conserva historial; continuar es otro movimiento. Llegar al centro no es llegada final del cliente.

## En esta pantalla
1. Tipo Box; 2. Tamaño Llenado libre Objetivo en peso; 3. Objetivo (lb).

[![Reenviar desde un hub](/help/media/operations-v2/es-forwarding-from-a-hub.png)](/help/media/operations-v2/es-forwarding-from-a-hub.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
