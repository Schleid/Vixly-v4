---
slug: incoming-packages
title: Revise los paquetes en camino
summary: Compare los anuncios de clientes con las recepciones y fechas previstas.
section: receiving-and-checking
order: 80
permissions: [ops.parcels.view]
conditions: []
routes: [/staff/parcels/incoming]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/IncomingPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsIncomingEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La lista de paquetes esperados ayuda a {brandName} a seguir los anuncios antes de la llegada. Una fecha prevista sirve para el seguimiento; no demuestra una entrega del transportista. Compruebe la ficha y las pruebas antes de decir al cliente que su mercancía llegó al almacén.

## Pasos
1. Abra **Por recibir** desde las vistas de paquetes. Elija la vista adecuada: paquetes esperados, atrasados u otra vista ofrecida.
2. Introduzca un seguimiento o código de cliente. Limite transportista, almacén y fechas para reducir los resultados y elija **Buscar**.
3. Compare seguimiento, contenido, fecha prevista y almacén. No sustituya el seguimiento del transportista por un número de pedido de tienda.
4. Lea el estado de recepción y la asociación al envío. Abra el enlace del paquete, cuando exista, para revisar la recepción real.
5. Utilice **Exportar (CSV)** solo cuando necesite una copia de trabajo de la lista filtrada. Mantenga privado ese archivo.

## Qué ocurre después
Siga los anuncios atrasados mediante el procedimiento de paquetes perdidos. Un retraso no demuestra una pérdida. Si una compra tiene varios seguimientos, compruebe cada anuncio por separado en lugar de considerar toda la compra como una caja recibida.

## Ejemplo práctico
Un cliente anunció un paquete previsto mañana. Revise transportista, seguimiento, cliente y fecha esperada en entrantes. El anuncio expresa una previsión; no demuestra que la caja esté en el almacén. Al llegar físicamente, recepción escanea la etiqueta y vincula el paquete en su registro real.

## Si la siguiente acción no está disponible
Una fecha prevista vencida no demuestra pérdida en almacén. Compruebe primero la entrega del transportista y el lugar, y busque recibidos y sin identificar. Ante otro anuncio del mismo seguimiento, investigue el existente antes de crear un registro operativo adicional.

## En esta pantalla
1. Transportista; 2. Almacén; 3. Previsto desde.

[![Revise los paquetes en camino](/help/media/operations-v2/es-incoming-packages.png)](/help/media/operations-v2/es-incoming-packages.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
