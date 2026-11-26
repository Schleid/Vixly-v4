---
slug: parcels
title: Encuentre un paquete
summary: Busque los paquetes recibidos y verifique su ficha antes de actuar.
section: receiving-and-checking
order: 70
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels, /staff/parcels/{parcelId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsParcelEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La lista permite encontrar un paquete recibido por {brandName}. El seguimiento del transportista identifica su entrega entrante; el identificador del paquete identifica la ficha del almacén. Compruebe ambos antes de actuar o informar al cliente. Dos cajas de un cliente siguen siendo dos fichas distintas.

## Pasos
1. Abra **Paquetes**. Elija la vista adecuada, por ejemplo todos los paquetes o los paquetes sin identificar.
2. Introduzca el identificador, seguimiento o datos de cliente admitidos por la búsqueda y elija **Buscar**. Limite el almacén si aparece esa opción.
3. Abra el identificador del resultado. Compare seguimiento, código de cliente, almacén y ubicación con la etiqueta física.
4. Lea el progreso y todas las retenciones. Consulte el estado, medidas y fotografías disponibles. Un paquete puede tener varias retenciones.
5. Utilice únicamente las acciones ofrecidas para el paquete correcto. Buscar o abrir una ficha no recibe, libera, mueve ni despacha la caja.

## Qué ocurre después
Si no lo encuentra, compruebe la escritura y el almacén antes de cambiar de lista. Un anuncio puede seguir entre los paquetes esperados. No cree otra recepción únicamente para conseguir un resultado en la búsqueda.

## Ejemplo práctico
Un cliente facilita un seguimiento del transportista. Búsquelo, abra el identificador correspondiente y compruebe cliente, almacén, estado y ubicación física. Lea el historial para distinguir recepción, revisión, bloqueo y movimiento. Utilice estante o lote actual para encontrar la caja. Abra el envío si la consulta trata del destinatario, servicio o conjunto de paquetes.

## Si la siguiente acción no está disponible
Un número parecido no coincide. Limpie filtros o revise vistas de entrantes y sin identificar antes de concluir que falta. Seguimiento del transportista, identificador del almacén, número de envío y seguimiento del cliente son distintos; conserve el número exacto para investigar.

## En esta pantalla
1. Código de cliente; 2. El número de rastreo del transportista; 3. Ubicación.

[![Encuentre un paquete](/help/media/operations-v2/es-parcels.png)](/help/media/operations-v2/es-parcels.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
