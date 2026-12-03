---
slug: pickup-counter
title: Entregar paquetes en el mostrador de recogida
summary: La recogida entrega paquetes reales a una persona válida para su empresa.
section: at-destination
order: 40
permissions: [ops.pickup.release]
conditions: []
routes: [/staff/pickup, /staff/pickup/{shipmentId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Pickup/PickupReleaseForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsPickupEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La recogida entrega paquetes reales a una persona válida para {brandName}. Compruebe los paquetes y las pruebas antes de entregarlos.

## Pasos
1. Abra el mostrador del almacén correcto y encuentre el envío.
2. Revise destinatario, paquetes presentes, bloqueos y pago. Complete la facturación o el pago ofrecido antes de entregar.
3. La entrega comprende los paquetes listos mostrados en ese almacén. Compare cada identificador con su etiqueta física antes de entregarlos.
4. Complete las pruebas solicitadas: tipo de persona, código, verificación de identidad, foto o firma según corresponda.
5. Examine la identificación pero introduzca solamente los últimos cuatro caracteres solicitados, nunca el número completo.
6. Elija **Entregar** después de todas las comprobaciones. Lea el resultado antes de otro paquete o cliente.

## Qué sucede después
La entrega registra paquetes seleccionados y pruebas. Los paquetes ausentes, bloqueados o impagados no quedan entregados porque se recogieron otros.

## Ejemplo práctico
Marc recoge el envío de Ana. Verifique que sea destinatario o persona nombrada válida. Compare cada identificador listo con las cajas. Resuelva facturación y pago ofrecidos y complete código, identificación, foto y firma requeridos. Introduzca solo los cuatro últimos caracteres solicitados. Entregue tras todos los controles y revise el registro.

## Si la siguiente acción no está disponible
La entrega comprende lo listo aquí, no cajas ausentes o bloqueadas. Firma el receptor, no el empleado. Si falta formulario, revise preparación, aduana, bloqueos, almacenaje facturado y pago. No copie el número de identidad completo en el campo de cuatro caracteres.

## En esta pantalla
1. El destinatario Marc Dubois; 2. Identificación presentada Documento de identidad Pasaporte Licencia de conducir Otra identificación; 3. Sus últimos 4 caracteres.

[![Entregar paquetes en el mostrador de recogida](/help/media/operations-v2/es-pickup-counter.png)](/help/media/operations-v2/es-pickup-counter.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
