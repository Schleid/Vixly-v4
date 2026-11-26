---
slug: holds
title: Revise retenciones y respuestas de clientes
summary: Comprenda una retención y registre la siguiente decisión ofrecida.
section: receiving-and-checking
order: 60
permissions: [ops.holds.manage]
conditions: []
routes: [/staff/holds]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Inspection/HoldsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Inspection/HoldAnswersCell.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsInspectionWorkEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Las retenciones explican por qué un paquete no puede seguir el trabajo normal de {brandName}. Un paquete puede tener varios motivos. Lea el motivo y la acción esperada antes de considerar que una respuesta o un pago resuelve toda la situación.

## Pasos
1. Abra **Retenciones**. Elija el motivo que debe tratar y compruebe el alcance del almacén mostrado.
2. Abra la ficha cuando corresponda y compare paquete físico y cliente antes de actuar. Lea todos los motivos.
3. Revise la respuesta del cliente y los documentos ofrecidos. Acepte o rechace la respuesta correspondiente mediante los controles disponibles y una explicación clara.
4. Utilice **Liberar** solo para un motivo realmente resuelto. Seleccione esa retención y añada una nota útil; resolver un motivo no elimina los demás.
5. Para mercancía no reclamada o una eliminación propuesta, consulte la decisión separada y la política de la empresa. Su aprobación no se sustituye por una simple liberación de retención.

## Qué ocurre después
Revise el resultado y las retenciones restantes. No deseche ni entregue mercancía únicamente porque abrió un panel de aprobación. Siga el proceso aprobado y conserve notas de lo ocurrido. Si falta la acción necesaria, investigue el requisito pendiente en lugar de escoger otro motivo al azar.

## Ejemplo práctico
Abra el paquete retenido y lea todos sus motivos. Para una pregunta al cliente, revise pregunta, respuesta, adjuntos y declaración juntos. Compruebe que la respuesta cumple el requisito antes de liberar. Un rechazo de inspección que requiere aprobar eliminación permanece en la zona controlada mientras espera la decisión separada.

## Si la siguiente acción no está disponible
Resolver una pregunta no elimina todas las retenciones. Aduana, identificación y cumplimiento son distintos. Liberar y eliminar no sirven para acortar la lista. Si falta la acción prevista, lea el estado y siguiente paso en lugar de recibir el paquete otra vez.

## En esta pantalla
1. Retenciones; 2. Sin reclamar tras 0 días.

[![Revise retenciones y respuestas de clientes](/help/media/operations-v2/es-holds.png)](/help/media/operations-v2/es-holds.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
