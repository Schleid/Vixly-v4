---
slug: door-pickup
title: Zonas y calendario de recogida
summary: Defina dónde recoge su empresa la mercancía en la dirección del remitente, qué días y a qué precio.
section: setting-up
order: 205
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/door-pickup]
related: [delivery-settings, pickup-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/DoorPickupSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/DoorPickup/CollectionAreaPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Site/SitePickupPage.razor
updated: 2026-12-02
review: needs-review
---

{brandName} puede recoger la mercancía en la dirección del remitente. Usted decide dónde, qué días y a qué precio, y el sitio web de la empresa muestra un **Calendario de recogidas** para que los clientes vean las próximas fechas de su código postal. La recogida a domicilio forma parte de algunos planes solamente; sin ella, esta página no aparece.

## Pasos
1. Abra **Recogida a domicilio**. Marque **Ofrecer recogida a domicilio**. Marque **El conductor cobra la tarifa de recogida en la puerta** si sus conductores cobran la tarifa en efectivo; si no, va en la factura del envío. Elija **Guardar**. Mientras ninguna zona esté en uso, el sitio no muestra nada.
2. Elija **Nueva zona de recogida**. Dele un nombre que sus clientes reconozcan, como un condado o un barrio, y elija el **Almacén al que va la mercancía**.
3. En **Códigos postales**, escriba los códigos que atiende, separados por comas o uno por línea. Un código que termina en * cubre todos los códigos que empiezan igual. Use **Ciudades** solo cuando las direcciones no tienen código postal. Una dirección pertenece a una sola zona: dos zonas en uso no pueden compartir un código.
4. Marque los **Días de recogida** y luego fije el horario con **Desde** y **Hasta**.
5. Fije la hora límite con **Reservar con estos días de antelación** y **Reservar antes de las**. Con 1 día y 17:00, una recogida del martes se reserva hasta el lunes a las 17:00, en la zona horaria de su empresa. Puede limitar las **Recogidas por día**.
6. Elija la **Tarifa**: **Gratis**, **Por recogida** o **Por pieza**, con su **Importe**. Puede hacerla gratuita a partir de cierto número de piezas con **Gratis a partir de estas piezas**, y añadir un **Cargo por recogida fallida**. Elija **Guardar**.
7. En la zona guardada, use **Fechas añadidas y bloqueadas** para añadir una fecha fuera de los días habituales o bloquear un festivo, y luego **Añadir la fecha**.

## Qué pasa después
El menú del sitio gana un enlace al **Calendario de recogidas**. Un visitante escribe su código postal y ve la zona, el horario, la hora límite, el precio y las fechas abiertas en las próximas ocho semanas. Un código postal fuera de toda zona lo indica, con un enlace para contactarle.

## Ejemplo
Una empresa recoge en el condado de Broward cada martes y jueves de 9:00 a 17:00, reserva hasta el día anterior a las 17:00 y cobra 15,00 por recogida, gratis a partir de 3 piezas. Escribe los códigos 330* y 333*, bloquea Acción de Gracias y añade un sábado antes de Navidad.

## Si la siguiente acción no está disponible
Desmarque **Esta zona está en uso** para dejar de ofrecer una zona sin perderla. Si se rechaza el guardado porque un código ya está atendido, cambie o detenga primero la otra zona. Cambiar una tarifa nunca altera recogidas ya reservadas: el precio se fija al reservar.

[![Recogida a domicilio](/help/media/operations-v2/es-door-pickup.png)](/help/media/operations-v2/es-door-pickup.png)

Ejemplo ficticio sobre los controles reales de la aplicación. Las opciones dependen del registro y de sus accesos. Seleccione la imagen para ampliarla.
