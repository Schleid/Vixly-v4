---
slug: manage-a-staff-account
title: Gestionar el estado de una cuenta del personal
summary: Estos controles afectan el acceso de otra persona a su empresa.
section: team-and-company
order: 30
permissions: [ops.staff.lock, ops.staff.suspend, ops.staff.reactivate, ops.staff.deactivate, ops.staff.reset_second_factor, ops.staff.end_sessions]
conditions: []
routes: [/staff/people/{userId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Estos controles afectan el acceso de otra persona a {brandName}. Compruebe identidad y motivo antes de cambiar estado o cerrar sesiones.

## Pasos
1. Busque la persona en **Personal** y abra su registro. Compare nombre, correo, estado y funciones.
2. Revise **Cuenta y seguridad**. Solo aparecen operaciones disponibles; su propia cuenta y el propietario tienen restricciones adicionales.
3. Si se ofrece, elija el estado en **Cambiar el estado**, indique **Motivo** y envíe la acción.
4. Utilice **Cerrar sesión en todas partes** solo para terminar sesiones actuales; no sustituye elegir el estado correcto.
5. Utilice **Restablecer la aplicación de autenticación** solo para una recuperación verificada. La persona configura después su propio autenticador.
6. Lea el resultado y reabra el registro para comprobar el estado antes de informar que terminó.

## Qué sucede después
Cerrar sesiones, cambiar estado y restablecer autenticación son tareas distintas. No restablezca autenticación para solucionar un menú ausente.

## Ejemplo práctico
Para interrumpir temporalmente el trabajo, abra la persona correcta y elija el estado apropiado con motivo factual. Para terminar accesos, use sesiones. Para un autenticador perdido, verifique la solicitud y restablezca si se ofrece; la persona configura su reemplazo.

## Si la siguiente acción no está disponible
Estado, sesiones y autenticador son distintos. Restablecer no crea asignación de almacén; cerrar sesiones no sustituye decidir estado. Compruebe persona y resultado. Propietario y cuenta propia tienen restricciones adicionales; no use otra cuenta para evitarlas.

## En esta pantalla
1. Cambiar el estado; 2. Motivo; 3. Cambiar el estado.

[![Gestionar el estado de una cuenta del personal](/help/media/operations-v2/es-manage-a-staff-account.png)](/help/media/operations-v2/es-manage-a-staff-account.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
