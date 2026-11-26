---
slug: api-and-webhooks
title: Revisar acceso API y webhooks
summary: La API permite leer datos de su empresa; los webhooks envían eventos a direcciones configuradas.
section: website-and-integrations
order: 40
permissions: [ops.settings.view]
conditions: [tenant_api]
routes: [/staff/settings/api/]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/ApiSettings/ApiSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/ApiSettings/WebhooksPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsApiSettingsEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La API permite leer datos de {brandName}; los webhooks envían eventos a direcciones configuradas. La API es de solo lectura.

## Pasos
1. Abra **API y webhooks** en Configuración.
2. Revise **Claves de API**, nombres, estado y último uso. Son credenciales de empresa, no acceso limitado a un cliente.
3. Revise **Webhooks**, direcciones, eventos y activación.
4. Consulte **Últimas entregas** y resultados recientes antes de suponer recepción.
5. Si aparecen controles, verifique programa y destino antes de crear claves, añadir direcciones o enviar pruebas.
6. Las credenciales nuevas se muestran una sola vez. Guárdelas de forma segura; nunca en capturas, ejemplos de ayuda ni mensajes a clientes.

## Qué sucede después
Consultar la lista no prueba la integración. Revocar o desactivar afecta la conexión; probar o reenviar transmite realmente un evento al destino configurado.

## Ejemplo práctico
Identifique programa antes de crear clave y servicio receptor antes de añadir webhook. Nombre la conexión y revise eventos. Guarde credenciales nuevas mediante el procedimiento seguro empresarial. Ante problemas, revise activación y resultado antes de probar o reenviar.

## Si la siguiente acción no está disponible
Una clave lee datos de empresa, no solo de un cliente. Probar o reenviar transmite un evento a la dirección. Un destino desactivado o clave revocada requiere decidir, no copiar secretos a tickets. La API lee; no sustituye modificar envíos.

## En esta pantalla
1. Dirección; 2. Eventos de seguimiento (recibido, salió, llegó, listo, entregado…); 3. Agregar.

[![Revisar acceso API y webhooks](/help/media/operations-v2/es-api-and-webhooks.png)](/help/media/operations-v2/es-api-and-webhooks.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
