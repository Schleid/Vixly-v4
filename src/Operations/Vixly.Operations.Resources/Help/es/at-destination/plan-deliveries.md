---
slug: plan-deliveries
title: Planificar y liquidar rutas de entrega
summary: La planificación asigna envíos a una ruta de su empresa.
section: at-destination
order: 50
permissions: [ops.delivery.plan]
conditions: []
routes: [/staff/delivery]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveriesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryRoutePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveryStopPlacePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeliveryEndpoints.cs
updated: 2026-12-10
review: needs-review
---

La planificación asigna envíos a una ruta de {brandName}. Preparación, salida, resultados y liquidación del efectivo son pasos distintos.

## Pasos
1. Abra entrega a domicilio, seleccione almacén y revise envíos e indicaciones de pago.
2. Elija día y conductor, seleccione envíos y utilice **Planificar la ruta**. Para papel, siga la opción de conductor identificado.
3. Abra la ruta y revise, ordene o quite paradas mientras se permita. **Ordenar la ruta** pone las paradas de la más cercana a la más lejana del almacén; una parada que no está en el mapa va al final hasta que use **Ubicar en el mapa** y **Guardar la ubicación**.
4. Utilice **Imprimir la hoja de ruta** cuando corresponda. Elija **Iniciar la ruta** al salir realmente.
5. Registre resultados reales mediante el procedimiento ofrecido. Revise avisos sin conexión o de código no confirmado.
6. Al regresar, compruebe efectivo y pagos de caja requeridos. Utilice **Liquidar** con el dinero realmente entregado y explique diferencias.

## Qué sucede después
Iniciar marca los paquetes en reparto y puede avisar a clientes. La liquidación refleja devoluciones, resultados y dinero reales; no es otro cobro.

## Ejemplo práctico
Elija almacén, día y conductor y envíos válidos. Revise orden y direcciones. Para papel, imprima la hoja; en teléfono, el conductor abre su ruta. Inicie al salir realmente. Al volver, concilie entregas, fallos, paquetes devueltos y efectivo. Liquide con el importe realmente entregado tras pagos de caja requeridos y explique diferencias.

## Si la siguiente acción no está disponible
Planificar no es salir; salir no es entregar. Añadir a ruta no habilita un impago bloqueado. Una parada sin conexión puede esperar confirmación. Liquidar no oculta fallo ni faltante: revise también paquetes devueltos.

## En esta pantalla
1. Día; 2. Repartidor Elegir un repartidor Ana Pierre; 3. DEMO-0001.

[![Planificar y liquidar rutas de entrega](/help/media/operations-v2/es-plan-deliveries.png)](/help/media/operations-v2/es-plan-deliveries.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
