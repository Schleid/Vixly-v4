---
slug: staff-and-partners
title: Nota para el personal y acuerdo de socios
summary: Publique lo que {brandName} registra sobre su personal, haga aceptar un acuerdo a los agentes asociados y de soporte, y vea quién lo hizo.
section: team-and-company
order: 303
permissions: [ops.legal.view]
conditions: []
routes: [/staff/legal/staff-documents]
related: [legal-settings, keeping-data]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/StaffDocumentsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/StaffNoticePage.razor
  - src/Operations/Vixly.Operations.Application/CustomerTerms/OperationsStaffDocuments.cs
updated: 2026-12-03
review: ok
---

Dos documentos protegen a las personas que trabajan en el espacio de {brandName} y a los clientes cuyos datos ven. Ambos se escriben y publican en **Condiciones y privacidad**, como las condiciones de los clientes.

## Nota para el personal
La **Nota para el personal** indica lo que la empresa registra sobre su personal: inicios de sesión, dispositivos y países, los cambios que hace cada persona y las posiciones de los conductores durante las rutas. Tras publicar una versión, cada miembro del personal, salvo el propietario, la ve en su siguiente página y selecciona **Lo he leído** antes de continuar. Cada uno lee cada nueva versión una vez.

## Acuerdo de agentes asociados y de soporte
El **Acuerdo de agentes asociados y de soporte** cubre la confidencialidad y el uso de los datos de los clientes. Los agentes asociados y el personal con el derecho de consulta de soporte (que no son propietario ni administrador) deben aceptarlo antes de que se abra su acceso: marcan la casilla y seleccionan **Acepto**. Cada nueva versión se acepta de nuevo.

## Pasos
1. Abra **Condiciones y privacidad**, elija el tipo y empiece una nueva versión a partir del texto inicial.
2. Complete cada punto escrito entre corchetes dobles, al menos en inglés, y luego en francés y español si su personal los lee.
3. Publique. No se envía ningún correo; las personas lo ven en su siguiente página.
4. Abra **Personal y socios** en el capítulo legal para seguirlo. **Leído por** o **Aceptado por** muestra cada persona con la hora, el idioma y la dirección IP; **Todavía no** muestra quién falta.

## Conviene saber
- Cada registro guarda la versión y una huella del texto exacto mostrado, así prueba lo que la persona leyó.
- Quien prefiera no aceptar puede cerrar sesión; su acceso sigue cerrado hasta que acepte.
- Los textos iniciales son un punto de partida, no un consejo legal: haga que su abogado los revise.
