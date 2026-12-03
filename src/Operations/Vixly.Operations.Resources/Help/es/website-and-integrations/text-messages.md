---
slug: text-messages
title: Revisar avisos SMS y WhatsApp
summary: Los avisos utilizan la cuenta conectada para su empresa.
section: website-and-integrations
order: 30
permissions: [ops.settings.view]
conditions: [text_messages]
routes: [/staff/settings/messages/]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Texts/TextSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsTextEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Los avisos utilizan la cuenta conectada para {brandName}. Los clientes eligen un canal disponible y dan consentimiento en el portal.

## Pasos
1. Abra mensajes en la parte Configuración del menú.
2. Revise la conexión del proveedor y los remitentes SMS y WhatsApp configurados.
3. Revise los eventos seleccionados para enviar avisos.
4. Para WhatsApp, compare la plantilla aprobada de cada aviso. Seleccionar un evento sin la configuración necesaria no demuestra entrega.
5. Revise mensajes recientes, canal y resultado del proveedor. Utilice el destino oculto parcialmente para investigar el caso.
6. Si se ofrece editar, mantenga privadas las credenciales y compruebe remitentes y plantillas antes de guardar. No copie secretos en tickets ni capturas.

## Qué sucede después
Un intento registrado no equivale a entrega. Consentimiento, canal elegido, configuración y resultado del proveedor determinan el resultado real.

## Ejemplo práctico
Revise proveedor conectado y remitentes SMS/WhatsApp. Compare cada aviso habilitado con evento y plantilla aprobada. Para un aviso faltante, revise resultado, canal elegido y consentimiento, sin suponer todos los canales para todos.

## Si la siguiente acción no está disponible
Un intento puede fallar en el proveedor. Falta de consentimiento o canal difiere de fallo de entrega. Conexión, evento y plantilla son pasos distintos. No ponga credenciales en respuestas, capturas ni registros de clientes.

## En esta pantalla
1. SMS desde (número o MG…); 2. WhatsApp desde (número); 3. Guardar la cuenta.

[![Revisar avisos SMS y WhatsApp](/help/media/operations-v2/es-text-messages.png)](/help/media/operations-v2/es-text-messages.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
