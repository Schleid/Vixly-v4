---
slug: inspection-queue
title: Trabaje la cola de inspección de cumplimiento
summary: Abra un paquete seleccionado, inicie la inspección y registre lo encontrado.
section: receiving-and-checking
order: 50
permissions: [ops.inspection.perform]
conditions: []
routes: [/staff/inspection/queue, /staff/inspection/queue/{inspectionId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionQueuePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionWorkPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/InspectionOutcomeForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionWorkEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La cola contiene los paquetes seleccionados para una revisión adicional en {brandName}. Es distinta del puesto que registra peso, dimensiones y estado. Lea el motivo de selección y las restricciones del destino antes de abrir la caja.

## Pasos
1. Abra **Cola de inspección**. Busque el identificador o filtre el almacén y abra el paquete.
2. Compare su identidad y declaración. Lea **Lo que dice la lista para este destino** para el destino mostrado.
3. Cuando empiece realmente a abrir e inspeccionar la caja, elija **Comenzar la inspección**. No inicie otras inspecciones únicamente para vaciar la lista de espera.
4. Registre los artículos encontrados, resultado, notas y fotos del contenido. Distinga lo observado de lo declarado por el cliente.
5. Si la retención requiere respuesta del cliente, explique **Lo que el cliente debe hacer** con palabras que pueda seguir. Complete los cargos y datos de contacto correspondientes.
6. Elija **Registrar el resultado** después de revisar.

## Qué ocurre después
Lea el resultado guardado y las retenciones restantes. Antes de desechar, registre la llamada al cliente y siga la política de la empresa; sigue siendo necesaria la aprobación indicada. Guardar el resultado no autoriza desechar inmediatamente el paquete.

## Ejemplo práctico
Una batería declarada activa revisión de cumplimiento. Abra la entrada y compare identificador, declaración y restricciones del destino con la caja física. Inicie al abrirla. Registre hallazgos, pruebas y resultado apropiado, incluido el requisito que deba cumplirse para un artículo restringido. Lea el estado guardado antes de devolver la caja al almacenamiento normal.

## Si la siguiente acción no está disponible
Revisar medidas no sustituye esta decisión. Un artículo ausente de la lista sugerida no es automáticamente aceptable: siga las reglas aplicables de empresa y transportista. Un rechazo pendiente de eliminación sigue bloqueado hasta la decisión separada requerida. No elija aceptable solo para vaciar la cola.

## En esta pantalla
1. Aprobado; 2. Observaciones; 3. El cliente debe Documentos requeridos Permiso requerido Valor por confirmar Cargo por pagar.

[![Trabaje la cola de inspección de cumplimiento](/help/media/operations-v2/es-inspection-queue.png)](/help/media/operations-v2/es-inspection-queue.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
