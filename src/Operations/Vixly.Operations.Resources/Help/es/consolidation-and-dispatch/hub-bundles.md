---
slug: hub-bundles
title: Consolidados de hub
summary: Un consolidado de hub lleva toda la zona de un hub en una sola unidad y rechaza lo que pertenece a otra zona.
section: consolidation-and-dispatch
order: 10
permissions: [ops.bundles.manage, ops.bundles.fill]
conditions: []
routes: []
related: [branches-and-warehouses, forwarding-from-a-hub]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/NewBundleForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/FillBundlePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/InnerBundlesPanel.razor
updated: 2026-11-05
review: needs-review
---

Un consolidado de hub lleva todo lo que {brandName} envía a la zona de un hub en una sola unidad: paquetes sueltos para el hub y sus ciudades, y consolidados cerrados para las ciudades. Viaja hasta el hub, donde se abre y su contenido se clasifica. El escaneo rechaza lo que va a otra zona y nombra la ciudad y el hub que la atiende, para que ningún paquete viaje al hub equivocado.

## Pasos
1. Compruebe que cada ciudad indique su hub en **Servido a través de**, en **Ubicaciones**. Una ciudad que no se sirve a través del hub no está en su zona.
2. En **Consolidados**, en **Nuevo consolidado**, elija el almacén que recibe los paquetes. En **Destino**, elija la zona del hub en **Zonas de hub**, luego el servicio y la regla de tamaño, y elija **Abrir consolidado**.
3. Elija **Llenar un consolidado** y escanee cada paquete de la zona. Un paquete para otra zona se rechaza, con su ciudad y su hub nombrados.
4. Para enviar los paquetes de una ciudad en una sola unidad, prepare primero un consolidado para esa ciudad, ciérrelo y luego escanee su número en el consolidado de hub. Una caja para una ciudad va primero en el consolidado de esa ciudad.
5. Mientras el consolidado de hub está abierto, un consolidado de dentro sale con **Retirar el consolidado** en **Consolidados dentro**.
6. Cierre el consolidado de hub con su peso y medidas, y póngalo en un despacho hacia el hub.

## Qué ocurre después
En el hub, el consolidado de hub se abre al escanearlo. Los consolidados de dentro quedan cerrados y esperan en **Por reenviar**, como los paquetes para las ciudades. Un consolidado de dentro nunca sale solo en un despacho antes de llegar al hub.

## Ejemplo práctico
Elija área del centro y escanee solo paquetes, cajas o lotes internos válidos para esa zona. Revise anidación antes de cerrar. Distinga identificadores interiores y exteriores para recibir, abrir y clasificar.

## Si la siguiente acción no está disponible
Un lote de centro no admite cualquier destino. Mantenga fuera unidades rechazadas. Reescanear contenido suelto puede contradecir embalaje; siga el procedimiento anidado y revise resultado.

## En esta pantalla
1. Almacén MIA · Demo receiving warehouse PAP · Port-au-Prince pickup point; 2. Destino PAP · Port-au-Prince pickup point; 3. Servicio Aéreo estándar.

[![Consolidados de hub](/help/media/operations-v2/es-hub-bundles.png)](/help/media/operations-v2/es-hub-bundles.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
