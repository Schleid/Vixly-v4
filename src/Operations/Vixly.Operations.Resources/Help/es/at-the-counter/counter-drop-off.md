---
slug: counter-drop-off
title: Reciba una entrega del cliente en mostrador
summary: Encuentre al cliente, elija el envío e introduzca las cajas entregadas.
section: at-the-counter
order: 10
permissions: [ops.counter.serve]
conditions: []
routes: [/staff/counter/, /staff/counter/customers/{customerId:guid}, /staff/counter/shipments/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterCustomerPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCounterEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La entrega en mostrador corresponde a mercancías llevadas directamente a {brandName}. Es distinta de la entrega de un transportista en la recepción del almacén. Encuentre primero al cliente y mantenga juntos su envío y sus cajas durante toda la visita.

## Pasos
1. Abra **Entrega en mostrador**. Introduzca teléfono, correo o código y elija **Buscar**. Confirme al cliente antes de continuar.
2. Revise sus envíos. Abra el correspondiente o complete el formulario ofrecido con origen, destino final, destinatario, servicio y cantidad de paquetes. Lea las condiciones del seguro elegido.
3. Para cada caja física, introduzca medidas reales y los artículos y valores declarados por el cliente. Respete unidades y moneda mostradas. Añada cada caja una vez y compruebe su etiqueta.
4. Compare cantidad introducida y esperada. Corrija errores antes del último paquete; completar la cantidad finaliza el envío y su importe.
5. Revise el envío guardado y continúe al paso de pago ofrecido para este cliente.
6. Elija **Borrar · siguiente cliente** antes de atender al siguiente cliente.

## Qué ocurre después
Finalizar el envío no demuestra un pago ni una salida. Lea el resultado y siga las instrucciones de caja. No utilice el formulario del cliente anterior para las cajas de la siguiente persona.

## Ejemplo práctico
Ana trae dos cajas para Marc en Puerto Príncipe. Busque a Ana, compruebe su situación y elija origen, punto de recogida o domicilio, nombre y teléfono del destinatario, servicio y cantidad de dos paquetes. Abra el envío e introduzca cada caja por separado. Para mercancías distintas, despliegue artículos adicionales e indique descripción, cantidad, valor unitario y nuevo/usado. Dos camisas de 15 cada una son cantidad 2 y valor unitario 15, no 30 cada una. Obtenga declaración/firma antes de completar la última caja.

## Si la siguiente acción no está disponible
El último paquete previsto finaliza el envío: añada suministros, revise seguro y corrija medidas o cantidad antes de introducirlo. Un cliente suspendido o sin situación válida no puede iniciar otro envío o paquete. Finalizar no cobra: revise la factura y continúe en caja. Compruebe las etiquetas antes del siguiente cliente.

## En esta pantalla
1. Destino Port-au-Prince pickup point · Port-au-Prince; 2. Servicio Aéreo estándar; 3. Número de paquetes.

[![Reciba una entrega del cliente en mostrador](/help/media/operations-v2/es-counter-drop-off.png)](/help/media/operations-v2/es-counter-drop-off.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.

## En esta pantalla — 2
1. Peso (lb); 2. Contenido; 3. Valor (USD).

[![Reciba una entrega del cliente en mostrador](/help/media/operations-v2/es-counter-drop-off-parcels.png)](/help/media/operations-v2/es-counter-drop-off-parcels.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
