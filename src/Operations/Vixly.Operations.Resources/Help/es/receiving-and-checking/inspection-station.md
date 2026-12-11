---
slug: inspection-station
title: Revise un paquete en el puesto de inspección
summary: Registre estado, medidas y fotos después de recibir un paquete.
section: receiving-and-checking
order: 40
permissions: [ops.inspection.check]
conditions: []
routes: [/staff/inspection, /staff/inspection/{parcelId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/InspectionPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/InspectionCheckForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionEndpoints.cs
updated: 2026-11-11
review: needs-review
---

El puesto registra la revisión física de los paquetes en {brandName}. Utilice la etiqueta de identificación del almacén, sin suponer que el seguimiento del transportista identifica la caja correcta. Esta revisión registra estado y medidas; puede seguir pendiente una inspección de cumplimiento.

## Pasos
1. Abra **Puesto de inspección**. Escanee o escriba el identificador en **Escanee la etiqueta de identificación** y elija **Abrir**.
2. Compare paquete, cliente y envío mostrados con la caja delante de usted. Deténgase si las etiquetas no coinciden.
3. Registre **Estado**, peso y dimensiones en las unidades mostradas. Mida la caja real en lugar de copiar una estimación de la tienda.
4. Añada la fotografía requerida del paquete. Añada fotos de daños cuando no esté intacto, y de la etiqueta cuando corresponda.
5. Si requiere más trabajo de cumplimiento, utilice **Apartar para inspección de cumplimiento** e indique el motivo. Esto no registra una inspección terminada.
6. Elija **Guardar y escanear el siguiente**. Lea el resultado antes de escanear otro paquete.

## Qué ocurre después
Revise las retenciones e instrucciones mostradas. Un paquete medido puede seguir esperando información del cliente o una inspección. Compruebe su ficha antes de enviarlo al siguiente puesto; guardar medidas no demuestra que esté listo para salir.

## Ejemplo práctico
Para una caja de 1 lb y 8 × 6 × 4 in, introduzca esos valores solo si aparecen libras y pulgadas. En configuración métrica, mida o convierta a las unidades mostradas. Elija la condición observada, añada la foto inicial y las pruebas de daño requeridas, y guarde. Reabra el paquete: medidas, condición y foto deben coincidir. Otra visita indica que está revisándolo nuevamente.

## Si la siguiente acción no está disponible
Las medidas o la foto inicial obligatoria faltantes impiden completar. El motivo junto a la casilla de cumplimiento explica la remisión; no es una nota general. Si la caja parece sospechosa, sepárela para inspección e indique por qué. Guardar medidas no elimina bloqueos de identificación, aduana o cumplimiento.

## En esta pantalla
1. Estado Intacto Dañado Mojado Abierto o vuelto a sellar Falta contenido; 2. Peso (lb); 3. Paquete.

[![Revise un paquete en el puesto de inspección](/help/media/operations-v2/es-inspection-station.png)](/help/media/operations-v2/es-inspection-station.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
