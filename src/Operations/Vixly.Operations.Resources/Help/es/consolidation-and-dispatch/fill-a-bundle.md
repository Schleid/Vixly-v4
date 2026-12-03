---
slug: fill-a-bundle
title: Escanear paquetes dentro de un lote
summary: El puesto registra los paquetes físicos introducidos en un lote de su empresa.
section: consolidation-and-dispatch
order: 20
permissions: [ops.bundles.fill]
conditions: []
routes: [/staff/bundles/fill, /staff/bundles/{bundleId:guid}/fill]
related: [bundles, hub-bundles]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/FillBundlePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsBundleEndpoints.cs
updated: 2026-11-11
review: needs-review
---

El puesto registra los paquetes físicos introducidos en un lote de {brandName}. Lea cada resultado antes de mover el siguiente paquete.

## Pasos
1. Abra **Llenar un consolidado**, escanee el lote o caja en **Escanee el código de barras del consolidado o de la caja** y elija **Abrir**.
2. Compare número, servicio y destino con la etiqueta física.
3. Escanee el paquete en **Escanee un paquete** y elija **Añadir** o use Intro del lector.
4. Lea el resultado y **Último escaneo**. Destino incorrecto, impagos o bloqueos pueden impedir añadirlo.
5. Mantenga fuera los paquetes rechazados. Investigue advertencias de envío dividido antes de continuar.
6. Utilice **Otro consolidado** antes de otro lote. Si se ofrece retirar, quite también el paquete físico.

## Qué sucede después
La lista y el nivel de llenado cambian tras los escaneos aceptados. Escanear contenido no cierra ni despacha el lote.

## Ejemplo práctico
Abra BD-DEMO-001 con su código y escanee el identificador de almacén de cada caja. Tras aceptar, compare último resultado y contenido con la caja que sostiene. Para cambiar, abra primero el otro lote; seguir en la pantalla anterior registra embalaje equivocado.

## Si la siguiente acción no está disponible
Servicio, destino, impago o bloqueo pueden rechazar. No introduzca una caja rechazada pensando corregir después. Una advertencia de envío dividido requiere decidir. Retirar del registro exige también sacar físicamente la caja.

## En esta pantalla
1. Escanee un paquete; 2. Añadir; 3. Retirar.

[![Escanear paquetes dentro de un lote](/help/media/operations-v2/es-fill-a-bundle.png)](/help/media/operations-v2/es-fill-a-bundle.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
