---
slug: invite-staff
title: Invitar a un miembro del personal
summary: Invite a cada persona a utilizar su propia cuenta en su empresa.
section: team-and-company
order: 10
permissions: [ops.staff.invite]
conditions: []
routes: [/staff/people]
related: [roles-and-warehouses, first-sign-in]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Invite a cada persona a utilizar su propia cuenta en {brandName}. Elija función y ámbito antes de enviar.

## Pasos
1. Abra **Personal** y despliegue **Invitar a una persona** si aparece el formulario.
2. Introduzca **Nombre completo**, **Correo electrónico** y **Idioma de los correos**. Confirme la dirección con la persona.
3. Elija deliberadamente **Rol**; no hay función preseleccionada. Revise qué trabajo incluye.
4. Elija **Dónde**: empresa, sucursal o almacén. Una función limitada al almacén no activa trabajo exclusivo de empresa.
5. Revise persona y ámbito, luego **Enviar la invitación**. La persona configura su propia cuenta.
6. Si se ofrece reenviar en el registro invitado, corrija el correo y utilice **Enviar la invitación de nuevo**. El nuevo enlace sustituye al anterior.

## Qué sucede después
Invitar no demuestra completar la configuración. Compruebe el estado antes de asignar trabajo y nunca reenvíe la invitación a otra persona.

## Ejemplo práctico
Invite al empleado con su correo verificado, idioma, función y almacén. Revise el ámbito: toda la empresa es más amplio que un almacén. La persona sigue su invitación y configura su cuenta; después compruebe estado y funciones.

## Si la siguiente acción no está disponible
No hay función preseleccionada. Ante correo incorrecto o enlace vencido, reenvíe desde el registro invitado en lugar de duplicarlo. El nuevo enlace sustituye al anterior. No conceda Administrador por un menú ausente; revise función y ámbito.

## En esta pantalla
1. Buscar; 2. Invitar a una persona +; 3. Nombre completo.

[![Invitar a un miembro del personal](/help/media/operations-v2/es-invite-staff.png)](/help/media/operations-v2/es-invite-staff.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
