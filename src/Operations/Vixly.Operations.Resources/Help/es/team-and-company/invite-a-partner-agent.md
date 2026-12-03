---
slug: invite-a-partner-agent
title: Invitar a un agente asociado en destino
summary: Un agente trabaja en un almacén asociado para su empresa.
section: team-and-company
order: 20
permissions: [ops.staff.invite]
conditions: [partner_agents]
routes: []
related: [partner-agents-at-a-glance, branches-and-warehouses]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Staff/StaffListPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsStaffEndpoints.cs
  - src/Operations/Vixly.Operations.Domain/Access/OperationsPermissions.cs
updated: 2026-11-11
review: needs-review
---

Un agente trabaja en un almacén asociado para {brandName}. Utilice la invitación de asociado en lugar de una invitación general de personal.

## Pasos
1. Abra **Personal** y **Invitar a un agente asociado** cuando existan almacenes asociados.
2. Introduzca nombre, correo e idioma. Compruebe quién utilizará la cuenta.
3. Elija **Almacén del socio** y compárelo con el trabajo real en destino.
4. Lea la explicación del trabajo asociado antes de **Enviar la invitación**.
5. La persona configura su propia cuenta y comprueba el almacén al entrar.
6. Si no aparece un almacén asociado, revise su configuración por el procedimiento habitual en lugar de elegir otro almacén.

## Qué sucede después
El trabajo queda limitado al almacén asignado. Cobrar depende además de la configuración de la empresa. No se abren otros clientes, tarifas ni administración de personal.

## Ejemplo práctico
Para un punto asociado, utilice la invitación de asociado y ese almacén exacto. Verifique nombre, correo e idioma. Tras configurar, el trabajo corresponde a llegadas, aduana, recogida o reparto concedidos allí.

## Si la siguiente acción no está disponible
Una invitación ordinaria para toda la empresa no sustituye la de asociado. Sin almacenes disponibles, revise operador y configuración. Cobrar es distinto y aparece solo donde se permite manejar dinero.

## En esta pantalla
1. Buscar; 2. Invitar a una persona +; 3. Nombre completo.

[![Invitar a un agente asociado en destino](/help/media/operations-v2/es-invite-a-partner-agent.png)](/help/media/operations-v2/es-invite-a-partner-agent.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
