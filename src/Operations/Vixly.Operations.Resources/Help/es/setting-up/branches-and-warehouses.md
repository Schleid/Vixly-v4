---
slug: branches-and-warehouses
title: Sucursales y almacenes
summary: Las sucursales y almacenes representan los lugares donde trabaja su empresa.
section: setting-up
order: 30
permissions: [ops.branches.view, ops.warehouses.view]
conditions: []
routes: [/staff/locations, /staff/locations/branch/{branchId:guid?}, /staff/locations/warehouse/{warehouseId:guid?}]
related: [customers-mailbox, storage-locations, printers]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/LocationsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/BranchFormPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/WarehouseFormPage.razor
updated: 2026-11-19
review: needs-review
---

Las sucursales y almacenes describen dónde trabaja {brandName}. Una sucursal es un país o mercado que usted atiende, por ejemplo Estados Unidos o Haití. Sus almacenes son los lugares reales allí: casillero, recepción, almacenamiento, puntos de retiro. Una sucursal no es «origen» ni «destino»: sus rutas y las funciones de cada almacén deciden qué va adónde.

## Pasos
1. Abra **Ubicaciones y contactos** y revise las listas de sucursales y almacenes a las que tiene acceso.
2. Para añadir un país que atiende, elija **Añadir una sucursal**: indique un código y un nombre, elija su país y, si el país lo exige, su identidad legal allí (razón social, número fiscal, menciones impresas en las facturas).
3. Deje **Oficina principal (opcional)** vacía si la sucursal no tiene oficina propia. Solo una sucursal con oficina puede aparecer en su sitio.
4. Para añadir un lugar, elija **Añadir un almacén**, elija su sucursal y escriba su código, nombre y dirección. La dirección debe estar en el país de la sucursal.
5. Seleccione las funciones reales del almacén y revise la visibilidad en el sitio. Elija **Guardar** cuando la edición esté disponible.
6. Para una ciudad atendida por un hub, elija ese hub en **Servido a través de**. Solo se ofrece un hub que no se sirve a través de nadie, y un hub queda en **Sin hub (directo)**: el campo aparece gris mientras **Hub (puerta de entrada)** está marcado. La zona del hub es el hub y cada almacén servido a través de él.

## Números por país
En **Contactos por país**, elija **Añadir un contacto**, el país, e ingrese cada número que llega a su centro de llamadas allí, uno por línea, y WhatsApp si lo usa. Su sitio los muestra en su página *Contacto* (para el país del visitante) y en su página de ubicaciones, países de la A a la Z. El email y el horario que ven sus clientes se configuran una sola vez para toda la empresa, en **Sitio web**, en **Contacto general**.

## Qué pasa después
Las facturas emitidas en un almacén imprimen la identidad legal de su sucursal cuando está indicada, y la de la empresa en caso contrario. Crear un almacén no configura estantes, impresoras ni precios; configúrelos por separado. La visibilidad en el sitio y la actividad son elecciones distintas; revise ambas antes de dar una dirección a los clientes.

## Ejemplo práctico
Cree la sucursal y luego su almacén con dirección, país y funciones correctos. Recepción recibe cajas del transportista; recogida atiende destinatarios. Para destino servido por centro, elija ese centro sin reemplazar la dirección final. Revise el árbol resultante.

## Si la siguiente acción no está disponible
El nombre no habilita recepción ni recogida. Compruebe funciones, actividad y servicios. Sucursal o país incorrectos afectan trayecto y visibilidad; verifique antes de nuevos envíos.

## En esta pantalla
1. Sucursales; 2. Almacenes; 3. Contactos por país.

[![Sucursales y almacenes](/help/media/operations-v2/es-branches-and-warehouses.png)](/help/media/operations-v2/es-branches-and-warehouses.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
