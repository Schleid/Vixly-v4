---
slug: data-requests
title: Responder una solicitud sobre datos
summary: Registre la solicitud de un cliente sobre sus datos personales, expórtelos, anonimícelos y lleve un expediente fechado.
section: team-and-company
order: 300
permissions: [ops.legal.view, ops.data_requests.handle]
conditions: []
routes: [/staff/legal/requests, /staff/legal/requests/{requestId:guid}]
related: [legal-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/DataRequestsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/DataRequestPage.razor
  - src/Operations/Vixly.Operations.Infrastructure/Legal/OperationsPersonData.cs
updated: 2026-12-03
review: needs-review
---

Los clientes pueden pedir a {brandName} ver, corregir o eliminar los datos personales que guarda sobre ellos, u oponerse a un uso. {brandName} responde como empresa responsable de esos datos. Abra **Solicitudes sobre datos** en el capítulo Legal para registrar cada solicitud, actuar y guardar la prueba de lo hecho y cuándo.

## Pasos
1. En **Registrar una solicitud**, escriba el código, el correo o el teléfono del cliente en **Código, correo o teléfono del cliente**, elija **Qué piden**, la fecha **Recibida** y describa la solicitud, y seleccione **Registrar la solicitud**. El plazo sigue el periodo fijado en **Ajustes legales**.
2. Para enviar al cliente sus datos, abra la solicitud y seleccione **Exportar los datos de esta persona**. Confirma con su código y se descarga un ZIP de archivos CSV: su cuenta, envíos, facturas, pagos, tickets, reclamaciones, aceptaciones de términos y más. Las fotos y firmas no se incluyen.
3. Para eliminar sus datos, marque **Entiendo que no se puede deshacer.** y seleccione **Anonimizar a esta persona**. Los nombres, el correo, el teléfono y la dirección se sustituyen, las sesiones y el registro de mensajes de texto se eliminan y la cuenta se cierra. Los números de envío y de factura, los importes, las fechas, los impuestos, los pagos y las aceptaciones se conservan, porque la ley los exige.
4. La anonimización se rechaza mientras el cliente tenga un envío en curso, dinero pendiente o una reclamación abierta; la página indica cuál. Resuélvalos primero.
5. Use **Añadir al expediente** para notas y marque la solicitud **Respondida** o **Cerrada** al terminar.

## Conviene saber
Las líneas se añaden y nunca se cambian. Una solicitud está **Vencida** cuando pasó su plazo y sigue abierta. Exportar y anonimizar requieren el derecho de responder solicitudes sobre datos; el rol Legal y cumplimiento lo tiene.
