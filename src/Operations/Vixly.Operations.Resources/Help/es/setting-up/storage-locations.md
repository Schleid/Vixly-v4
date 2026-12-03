---
slug: storage-locations
title: Ubicaciones de almacenamiento y sus códigos
summary: Las ubicaciones identifican estantes o zonas utilizados por su empresa dentro de un almacén.
section: setting-up
order: 50
permissions: [ops.warehouses.manage]
conditions: []
routes: [/staff/locations/warehouse/{warehouseId:guid}/storage]
related: [branches-and-warehouses, printers]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/StorageLocationsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ZoneSelect.razor
updated: 2026-10-25
review: needs-review
---

Las ubicaciones identifican estantes o zonas utilizados por {brandName} dentro de un almacén. Sus códigos permiten que el personal se refiera al mismo lugar al guardar o buscar paquetes. Compruebe el almacén antes de añadir una ubicación; cada código pertenece a su lista.

## Pasos
1. Abra **Ubicaciones** para el almacén desde la lista de ubicaciones generales.
2. En **Agregar una ubicación**, introduzca **Código** según el código previsto para el estante o zona física.
3. Elija **Zona** y seleccione **Agregar**.
4. Compruebe que el código nuevo aparece en la lista antes de utilizarlo en el almacén.
5. Para modificar una ubicación existente, cambie la zona o **En uso** y seleccione **Guardar** en esa fila.

## Qué ocurre después
El código no puede cambiarse después de crear la ubicación. Puede modificar su zona y disponibilidad sin renombrarla. Mantenga las etiquetas físicas de acuerdo con el código guardado. Añadir una ubicación no mueve paquetes ni imprime una etiqueta de estante desde esta página; la colocación es una tarea distinta.

## Ejemplo práctico
En el almacén correcto, cree códigos legibles en señales físicas y elija la zona de uso correspondiente. Guarde y etiquete el lugar. Al guardar un paquete, seleccione el mismo estante en su registro.

## Si la siguiente acción no está disponible
El estante pertenece a su almacén; códigos iguales en otro lugar son distintos. Crearlo no traslada cajas. Investigue mercancía registrada antes de retirar un lugar.

## En esta pantalla
1. Código; 2. Zona; 3. Agregar.

[![Ubicaciones de almacenamiento y sus códigos](/help/media/operations-v2/es-storage-locations.png)](/help/media/operations-v2/es-storage-locations.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
