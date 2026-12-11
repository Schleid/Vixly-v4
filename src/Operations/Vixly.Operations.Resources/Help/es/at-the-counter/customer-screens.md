---
slug: customer-screens
title: Utilice pantallas de clientes en mostrador
summary: Prepare un dispositivo separado y envíe solo el trabajo del cliente correspondiente.
section: at-the-counter
order: 20
permissions: [ops.counter.serve, ops.payments.take]
conditions: []
routes: [/staff/screens]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Screens/ScreensPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Screens/ScreenSendPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsScreenEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Una pantalla permite al cliente completar por sí mismo los pasos ofrecidos de pago o firma en {brandName}. Es un navegador destinado al cliente, no otro puesto del personal. Mantenga privada su sesión y no entregue al cliente un navegador conectado como empleado.

## Pasos
1. Abra **Pantallas de clientes**. Revise las pantallas preparadas para el almacén antes de añadir otra.
2. Para una nueva pantalla, elija almacén y un nombre reconocible. Utilice **Agregar y obtener su código** únicamente para el dispositivo físico previsto.
3. Abra la dirección indicada en ese dispositivo, en un navegador sin sesión del personal. Introduzca el código de vinculación mostrado por la configuración. Mantenga ese código dentro del proceso de preparación.
4. En el paso correspondiente del envío o caja, compruebe el cliente y elija la pantalla correcta cuando se ofrezca enviarlo.
5. Deje que el cliente complete sus elecciones. Compruebe el resultado del lado del personal; mostrar una página no demuestra que terminaron pago o firma.

## Qué ocurre después
Compruebe lo mostrado antes del siguiente cliente. Utilice las acciones de limpieza o finalización previstas y no deje los datos anteriores visibles para otra persona. Una pantalla sin vincular debe completar su configuración antes de utilizarse.

## Ejemplo práctico
Nombre la tableta según mostrador y almacén, añádala y obtenga su código. En la tableta utilice una sesión sin acceso de personal e introduzca el código en la dirección mostrada. Desde caja o envío seleccione la pantalla correcta y envíe solo el pago o declaración del cliente actual. El cliente lee, paga o firma; el empleado comprueba el resultado.

## Si la siguiente acción no está disponible
Si sigue visible una visita anterior, límpiela antes del siguiente cliente. Un nuevo código sustituye la asociación anterior; no es acceso reutilizable de personal. Nunca publique ese código en imágenes de ayuda. Enviar una página no confirma pago ni firma.

## En esta pantalla
1. Almacén MIA · Demo receiving warehouse PAP · Port-au-Prince pickup point; 2. Nombre; 3. Agregar y obtener su código.

[![Utilice pantallas de clientes en mostrador](/help/media/operations-v2/es-customer-screens.png)](/help/media/operations-v2/es-customer-screens.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
