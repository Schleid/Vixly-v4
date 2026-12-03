---
slug: customs
title: Registrar una actualización de aduana
summary: Registre decisiones aduaneras realmente aplicables a la carga de su empresa.
section: at-destination
order: 20
permissions: [ops.customs.record]
conditions: []
routes: []
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/ArrivalPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Arrivals/GetOperationsArrival/GetOperationsArrivalUseCase.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Registre decisiones aduaneras realmente aplicables a la carga de {brandName}. Llegar al almacén no equivale a despacho aduanero.

## Pasos
1. Abra la llegada del despacho y almacén correspondientes.
2. Localice **Aduana** cuando el almacén gestione aduanas.
3. Elija cuidadosamente **Para**: todo el despacho o el objeto ofrecido. Compruebe el número antes de una actualización general.
4. Seleccione el paso real en **Paso**.
5. Para una retención, indique **Mensaje para el cliente (solo retenido)** con una explicación clara apropiada para el cliente.
6. Elija **Registrar** y revise los registros afectados. No registre una liberación supuesta ni solamente prevista.

## Qué sucede después
Los paquetes retenidos no pueden recogerse ni reenviarse hasta su liberación aduanera. Esta no paga los cargos ni elimina otras condiciones de entrega.

## Ejemplo práctico
La decisión afecta un lote recibido aún presente. Abra la llegada, elija ese lote y el paso aduanero real. Para retención, escriba la explicación para el cliente. Elija todo el despacho solo si la decisión real cubre esa carga, no para ahorrar la verificación.

## Si la siguiente acción no está disponible
La actualización afecta lo recibido y aún presente, no lo ausente ni reenviado. Una retención impide recogida y reenvío hasta liberarse. Liberar aduana no paga cargos ni elimina otro bloqueo. Registrar no solicita a las autoridades realizar el paso.

## En esta pantalla
1. Paso En aduana Despachado Retenido; 2. Para Todo el despacho; 3. Mensaje para el cliente (solo retenido).

[![Registrar una actualización de aduana](/help/media/operations-v2/es-customs.png)](/help/media/operations-v2/es-customs.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
