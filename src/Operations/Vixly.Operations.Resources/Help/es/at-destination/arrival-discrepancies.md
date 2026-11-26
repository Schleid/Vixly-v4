---
slug: arrival-discrepancies
title: Investigar faltantes y sobrantes en la llegada
summary: Las diferencias señalan carga distinta de la prevista en su empresa.
section: at-destination
order: 30
permissions: [ops.arrivals.receive]
conditions: []
routes: [/staff/arrivals/discrepancies]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/DiscrepanciesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Arrivals/DiscrepancyRows.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsArrivalEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Las diferencias señalan carga distinta de la prevista en {brandName}. Investigue los paquetes físicos antes de decidir el resultado.

## Pasos
1. Abra **Diferencias** y **Solo abiertos**. Utilice **Todos** para casos anteriores.
2. Compare número, tipo de diferencia, despacho y almacén.
3. Revise recepción, documentos y zona física de almacenamiento. Un escaneo omitido no significa automáticamente pérdida.
4. En una línea con controles, elija **Resultado** conforme a la investigación.
5. Indique **Nota** con pruebas y acción realizada. Marque perdido solo un faltante cuando se ofrezca esa opción y esté confirmado.
6. Elija **Resolver** y compruebe el estado. Conserve la referencia al pasar el seguimiento a otra persona.

## Qué sucede después
Un resultado perdido puede avisar al cliente según la configuración. Cerrar una diferencia describe hechos establecidos, no oculta un caso sin resolver.

## Ejemplo práctico
El manifiesto espera dos lotes y llega uno. Investigue número, despacho, entrega al transportista y zona de descarga. Si llega el segundo después, recíbalo normalmente y revise la diferencia actualizada. Si se establece pérdida, elija perdido con nota factual; resuelto debe corresponder a hechos establecidos.

## Si la siguiente acción no está disponible
Perdido y resuelto son distintos. Perdido puede generar excepción y aviso al cliente: no lo use por un escaneo sin investigar. Separe sobrantes hasta identificarlos. Cerrar la diferencia no traslada físicamente la mercancía al lugar correcto.

## En esta pantalla
1. Resultado; 2. Nota; 3. Resolver.

[![Investigar faltantes y sobrantes en la llegada](/help/media/operations-v2/es-arrival-discrepancies.png)](/help/media/operations-v2/es-arrival-discrepancies.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
