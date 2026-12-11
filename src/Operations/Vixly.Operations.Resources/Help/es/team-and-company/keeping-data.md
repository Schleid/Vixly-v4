---
slug: keeping-data
title: Conservación de datos: cuánto se guarda cada tipo
summary: Fije cuánto se conservan las cuentas cerradas, fotos y firmas, conversaciones y mensajes de texto, y vea la limpieza de cada noche.
section: team-and-company
order: 302
permissions: [ops.legal.view]
conditions: []
routes: [/staff/legal/retention]
related: [data-requests, legal-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/RetentionPage.razor
  - src/Operations/Vixly.Operations.Application/Legal/OperationsRetentionCleanup.cs
updated: 2026-12-03
review: ok
---

En **Conservación de datos**, dentro del capítulo legal, usted elige cuánto tiempo {brandName} conserva cuatro tipos de datos personales. Un tipo dejado vacío se conserva hasta que usted decida. Su abogado confirma los plazos para los países de sus clientes y para los registros fiscales y de transporte que debe guardar.

## Lo que elimina cada plazo
- **Cuentas de clientes cerradas**: la cuenta se anonimiza como en una solicitud sobre datos, contando desde el día en que se cerró. Se sustituyen los nombres, el correo, el teléfono y la dirección; los envíos, facturas, pagos y aceptaciones de términos se conservan. Una cuenta con un envío en camino, un importe adeudado o una reclamación abierta espera a que termine; la limpieza la cuenta **En espera**.
- **Fotos de paquetes y de entrega, firmas**: se eliminan las fotos de los paquetes y la foto y la firma tomadas en la puerta o en el mostrador. El paquete y el registro de entrega se conservan.
- **Conversaciones de tickets y reclamaciones**: se borran los mensajes de los tickets resueltos y de las reclamaciones cerradas, contando desde su cierre. El ticket o la reclamación, sus pasos y sus importes se conservan.
- **Registro de mensajes de texto**: se elimina el registro de los mensajes de texto y de WhatsApp enviados a los clientes.

Las posiciones de los conductores se conservan siempre siete días y luego se eliminan; ese plazo es fijo.

Un nuevo aviso de privacidad iniciado desde el texto inicial en **Condiciones y privacidad** incluye estos plazos, y el plazo de respuesta de los ajustes legales. Un tipo dejado vacío queda como un punto que completar antes de publicar.

## Pasos
1. Abra **Conservación de datos** y escriba un número de meses para cada tipo que quiera limpiar, de 1 a 120. Deje un tipo vacío para conservarlo.
2. Seleccione **Guardar** y confirme con su código.
3. Cuando un plazo es nuevo o más corto, la página muestra primero cuántos registros eliminaría hoy. Todavía no se elimina nada. Seleccione **Guardar y eliminar de noche** para confirmar.
4. Cada noche la limpieza aplica los plazos, por lotes. **Últimas limpiezas** muestra cada ejecución con lo que eliminó.

Solo el personal con el derecho de gestión legal puede cambiar los plazos; el derecho de consulta legal muestra la página en solo lectura. Cada cambio y cada ejecución quedan en la auditoría.
