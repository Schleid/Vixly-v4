---
slug: door-pickups
title: Recogidas a domicilio
summary: Ver, reservar, mover y cancelar las recogidas en la dirección del remitente.
section: at-the-counter
order: 95
permissions: [ops.door_pickups.manage]
conditions: []
routes: [/staff/pickups/, /staff/pickups/new]
related: [door-pickup, shipments-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupFormPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDoorPickupDeskEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Components/Delivery/PickupStopItem.razor
  - src/Operations/Vixly.Operations.Web/Components/Delivery/DeliveriesPage.razor
updated: 2026-12-02
review: ok
---

{brandName} recoge mercancía en la dirección del remitente dentro de sus zonas de recogida. Los clientes reservan desde su cuenta; usted también puede reservar por ellos, por ejemplo por teléfono. Esta página muestra cada recogida por fecha para que el equipo sepa adónde ir.

## Pasos
1. Abra **Recogidas a domicilio**. La lista muestra las próximas dos semanas. Cambie **Desde** y **Hasta**, elija una zona si tiene varias y elija **Mostrar**.
2. Cada línea da el número de recogida, la fecha y el horario, el cliente y el envío, la dirección y el teléfono del día, la mercancía y el **Precio** fijado al reservar.
3. Para reservar por un cliente, elija **Reservar una recogida para un cliente**. Escriba el **Número o correo del cliente** y, si la mercancía no está en su domicilio, el **Código postal de la recogida**, y elija **Buscar**.
4. Elija la **Fecha de recogida**, la hora en **Mercancía lista desde**, el **Envío** al que pertenece, la dirección, el **Teléfono el día de la recogida**, el número de **Bultos** y **Qué recogemos**. Elija **Reservar la recogida**.
5. Para cambiar la fecha de una recogida solicitada, escriba la **Nueva fecha** y elija **Mover**. Para cancelarla, escriba el **Motivo** y elija **Cancelar la recogida**.

## Qué pasa después
El cliente recibe un correo cuando se reserva, mueve o cancela una recogida, con un enlace a sus recogidas. Una fecha que llegó a su límite de recogidas por día aparece como **Completo**. El personal puede mover o cancelar una recogida después del plazo de reserva; el cliente no, y debe contactarle.

## En ruta y de vuelta en el almacén
1. En **Entrega a domicilio**, la lista **Recogidas a domicilio sin ruta** muestra las recogidas que aún no están en una ruta. Márquelas al planificar una ruta de la misma fecha; una ruta puede llevar solo recogidas, o recogidas y entregas.
2. En la ruta, el conductor registra cada recogida con **Guardar como recogido** (quién entregó la mercancía y los bultos recogidos) o **Guardar como fallida** (por qué). Cuando el conductor cobra en la puerta, el formulario muestra el monto; marque **No pagado en la puerta** si el cliente no puede pagar. La hoja de ruta también lista las recogidas.
3. Cuando vuelva el conductor, muestre **Por recibir**, elija **Recibir** para cada recogida y luego **Agregar los bultos en el mostrador** para ponerlos en el envío.
4. La tarifa de recogida, por los bultos recogidos, y el cargo por recogida fallida cuando la mercancía no estaba lista o no había nadie, van en la factura del envío. El envío espera sus recogidas antes de ser definitivo.

## Ejemplo
Un cliente llama el lunes a las 18:00, después del plazo para el martes. Usted reserva la recogida para el jueves, la siguiente fecha abierta, para 2 bultos de efectos personales. El precio sigue la zona: 15,00 por recogida.

## Si la siguiente acción no está disponible
*Ninguna zona de recogida cubre esta dirección* significa que el código postal está fuera de todas las zonas en uso; revise las zonas en Ajustes → Recogida a domicilio. Si el cliente no tiene envíos que salgan del almacén de la zona, cree primero el envío. Esta página requiere el permiso para reservar recogidas a domicilio y solo aparece si su plan incluye la recogida a domicilio.

[![Recogidas a domicilio](/help/media/operations-v2/es-door-pickups.png)](/help/media/operations-v2/es-door-pickups.png)

Ejemplo ficticio sobre los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
