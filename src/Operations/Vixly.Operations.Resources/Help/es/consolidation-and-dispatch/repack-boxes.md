---
slug: repack-boxes
title: Preparar una caja de reembalaje
summary: Una caja reúne paquetes de un envío consolidado de su empresa.
section: consolidation-and-dispatch
order: 30
permissions: [ops.bundles.manage, ops.bundles.fill]
conditions: []
routes: [/staff/bundles/boxes, /staff/bundles/boxes/{boxId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Bundles/RepackBoxesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Bundles/RepackBoxPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsBundleEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Una caja reúne paquetes de un envío consolidado de {brandName}. Respete el método de consolidación elegido para el envío.

## Pasos
1. Abra los envíos consolidados desde lotes y encuentre el envío.
2. Compruebe su método. Si aparece el control de cambio, modifíquelo solo antes de comenzar el embalaje.
3. Para reembalar, elija **Iniciar la caja** si se ofrece o abra la caja existente.
4. Compare la lista prevista con los paquetes físicos. Escanee cada uno con **Escanee un paquete** y **Añadir**.
5. Compruebe la cantidad interior y retire contenido incorrecto físicamente y del registro cuando se ofrezca.
6. Al terminar, introduzca peso y dimensiones reales de la caja embalada, elija **Cerrar** y después **Imprimir etiqueta**.

## Qué sucede después
La caja cerrada puede seguir el procedimiento de agrupación. La ubicación en estante o lote ayuda a encontrar un paquete, pero no prueba que esté dentro de esta caja.

## Ejemplo práctico
Abra el envío consolidado para reembalaje. Inicie su caja y escanee los paquetes previstos comparando dentro frente a total. Si uno sigue en estante, localícelo y verifique su identificador. Pese y mida la caja exterior completa, ciérrela y use su código al agrupar.

## Si la siguiente acción no está disponible
Mantener cajas originales juntas y reembalar en otra caja son métodos distintos. Cámbielo solo mientras se permita. Un paquete ya embalado o agrupado no se reasigna fingiendo otro envío. Cerrar la caja no despacha su contenido.

## En esta pantalla
1. Escanee un paquete; 2. Añadir; 3. Peso bruto (lb).

[![Preparar una caja de reembalaje](/help/media/operations-v2/es-repack-boxes.png)](/help/media/operations-v2/es-repack-boxes.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
