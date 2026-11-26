---
slug: roles-and-warehouses
title: Entender funciones y ámbito de almacén
summary: Una función describe el trabajo permitido en su empresa.
section: team-and-company
order: 40
permissions: [ops.roles.view]
conditions: []
routes: [/staff/roles, /staff/roles/{roleId:guid}, /staff/roles/new]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/RolesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/RoleFormPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffMemberPage.razor
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
updated: 2026-11-11
review: needs-review
---

Una función describe el trabajo permitido en {brandName}. Su asignación determina qué sucursal o almacén cubre.

## Pasos
1. Abra **Roles** y revise nombres, estado activo y cantidad de personas.
2. Abra una función para consultar su contenido cuando se ofrezca el detalle.
3. Compárela con las tareas reales. El nombre solo no describe todo su contenido.
4. Lea la explicación del nivel empresa. Esas tareas no funcionan con una función limitada a una sucursal o almacén.
5. En un registro del personal, compare cada función con su ámbito, no solo el nombre.
6. Distinga Administrador integrado de funciones personalizadas: su contenido no se modifica. Utilice controles ofrecidos solo para el cambio aprobado.

## Qué sucede después
Modificar una función puede afectar a todos sus titulares. Cambiar el ámbito de una persona cambia dónde trabaja, sin crear otra función.

## Ejemplo práctico
Una función de recepción en MIA cubre ese almacén; a nivel empresa puede cubrir más. Revise permisos y después asignación y ámbito de la persona. Una tarea exclusiva de empresa necesita ese nivel aunque el permiso figure en una función de almacén.

## Si la siguiente acción no está disponible
Editar una función compartida afecta a todos sus titulares. Asignarla a una persona es distinto de editar su contenido. Administrador integrado es fijo. Elija nombre laboral y revise permisos en lugar de confiar en el nombre.

## En esta pantalla
1. Nombre; 2. Ver al personalsolo a nivel de empresa.

[![Entender funciones y ámbito de almacén](/help/media/operations-v2/es-roles-and-warehouses.png)](/help/media/operations-v2/es-roles-and-warehouses.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
