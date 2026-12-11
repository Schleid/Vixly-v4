---
slug: book-a-door-pickup
title: Reservar una recogida a domicilio
summary: Pida a la empresa que recoja su mercancía en su dirección en una de sus fechas de recogida.
section: shipping
order: 40
permissions: []
conditions: [door_pickup]
routes: [/customer/pickups]
related: [create-a-shipment]
sources:
  - src/Customer/Vixly.Customer.Web/Components/Portal/PickupFormPage.razor
  - src/Customer/Vixly.Customer.Web/Components/Portal/PickupsPage.razor
  - src/Customer/Vixly.Customer.Web/Portal/CustomerPickupEndpoints.cs
updated: 2026-12-02
review: ok
---

{brandName} puede recoger su mercancía en su dirección ciertos días. Usted reserva la recogida para uno de sus envíos, y el precio se muestra antes de reservar.

## Pasos
1. Abra **Recogidas** y elija **Solicitar una recogida**.
2. Revise el **Código postal** de la dirección donde está la mercancía y elija **Ver las fechas de recogida**. Verá el horario de recogida, el precio y el plazo de reserva de su zona.
3. Elija una **Fecha de recogida**. Una fecha marcada **Completo** no se puede reservar.
4. Indique **Mercancía lista desde**, elija el **Envío** al que pertenece la mercancía y revise la dirección y el **Teléfono el día de la recogida**.
5. Si el formulario ofrece **Bultos por tipo (opcional)**, puede indicar cuántos de cada tipo. Indique el número de **Bultos** y **Qué recogemos**, y elija **Reservar la recogida**.

## Qué pasa después
Recibe un correo con el número de recogida, la fecha, el horario y la dirección. Tenga la mercancía lista y a alguien en la dirección. Sus recogidas aparecen en la página **Recogidas**; puede cancelar una con **Cancelar la recogida** hasta su plazo de reserva.

Después de la recogida, la lista la muestra como recogida o fallida. La tarifa de recogida se agrega a la factura de su envío, con un cargo por recogida fallida cuando la mercancía no estaba lista o no había nadie.

## Ejemplo
Su empresa recoge los martes, acepta reservas hasta el día anterior a las 17:00 y cobra 15,00 por recogida, gratis a partir de 3 bultos. El domingo por la noche reserva el martes para 3 cajas: la recogida es gratis.

## Si la siguiente acción no está disponible
Si ninguna zona cubre su código postal, lleve su mercancía a uno de los almacenes de la empresa. Si no aparece ningún envío, cree primero el envío. Después del plazo de reserva, contacte a la empresa para cambiar una recogida.

[![Reservar una recogida a domicilio](/customer/help/media/v2/es-pickup.png)](/customer/help/media/v2/es-pickup.png)

Ejemplo ficticio. Use la dirección y los datos de su propia cuenta. Seleccione la imagen para ampliarla.
