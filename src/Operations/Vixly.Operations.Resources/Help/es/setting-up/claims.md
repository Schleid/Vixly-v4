---
slug: claims
title: Reclamaciones
summary: Tramitar un envío perdido, dañado, incompleto o con retraso desde el primer aviso hasta el pago, y recobrar de aseguradoras y transportistas.
section: setting-up
order: 72
permissions: [ops.claims.handle, ops.claims.approve, ops.insurance.manage]
conditions: []
routes: [/staff/claims/]
related: [insurance-setup, ticket-desk]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Claims/ClaimSettingsPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Tickets/TicketPage.razor
updated: 2026-11-08
review: needs-review
---

**Reclamaciones** reúne, por cada incidente en {brandName}, la solicitud del cliente y los recobros de la empresa frente a aseguradoras, transportistas o socios.

## Abrir una reclamación
1. Abra **Reclamaciones** y, en **Abrir una reclamación**, escriba el número de seguimiento de su empresa, el número de envío o el número de un paquete. Con el número de un paquete, la reclamación trata de ese paquete.
2. Elija qué ocurrió (**Perdido**, **Dañado**, **Falta algo**, **Con retraso**), el día en que se descubrió, el importe que reclama el cliente y lo que dice.
3. Marque la casilla de reclamación propia de la empresa cuando ningún cliente reclama: lo que la empresa pide a otros va en **Lo que reclama la empresa**.

Una reclamación por envío y tipo: una segunda se rechaza, para que todo el incidente quede en un solo lugar. Una reclamación abierta después del plazo de la empresa se acepta y se marca **Fuera de plazo**.

Desde un ticket de daño o reclamación, **Abrir una reclamación** completa el formulario con la referencia y las palabras del ticket.

## Trabajarla
- **Pruebas** muestra lo que ya se sabe de cada paquete (contenido y valor declarados, peso, recibido dañado, fotos) junto a los archivos que añada (PDF, PNG o JPEG hasta 10 MB).
- **Cobertura encontrada** muestra si el envío estaba asegurado (certificado y póliza) o las condiciones de responsabilidad de la empresa y su máximo.
- En **Dónde ocurrió y quién fue responsable**, confirme la sugerencia, indique la **Reserva** (lo que la empresa espera pagar) y guarde.
- Pase la reclamación a **Esperando al cliente** o **En revisión**, o regístrela como **Presentada a la aseguradora** con el número de siniestro.
- Escriba al cliente, o añada una **Nota interna** que el cliente nunca ve. El cliente recibe un enlace por correo por cada mensaje y por la decisión, nunca por una nota.

## Decidir y liquidar
1. En **Decisión y liquidación**, elija **Aceptada en su totalidad**, **Aceptada en parte** o **Denegada**, el deducible y cualquier depreciación o límite, el importe ofrecido y el motivo que ve el cliente.
2. Registre la liquidación: crédito en la cuenta, reembolso u otra forma, el importe y una referencia. El dinero pasa por Finanzas.
3. Por encima del importe de aprobación de la empresa, o si no hay, alguien que puede aprobar liquidaciones selecciona **Aprobar** primero, o liquida por sí mismo.

## Recobrar y cerrar
En **Lo que reclama la empresa**, añada las reclamaciones propuestas según lo que se sabe (la cobertura del cliente, la aseguradora de la empresa cuando su equipo o almacén fue responsable, el transportista que trajo un paquete recibido dañado), o añada una a mano. Registre para cada una su número, el plazo de aviso, lo recibido y cómo va. El aviso que dar primero aparece arriba. Cuando la reclamación del cliente está liquidada o denegada y no queda nada pendiente, seleccione **Cerrar la reclamación**.

## Ajustes
En **Seguro**, en **Ajustes de reclamaciones**, quien gestiona el seguro fija el importe que quien tramita liquida solo y los días para reclamar cada tipo (en blanco: sin plazo). Cambiar el importe le pide confirmar su identidad.

Marque **Los clientes pueden abrir reclamaciones en el portal del cliente** para permitir crearlas desde un envío registrado. Desactivado por defecto; el seguimiento sigue disponible.

## En esta pantalla
1. Número de seguimiento, de envío o de paquete; 2. Qué ocurrió Perdido Dañado Falta algo Con retraso; 3. Descubierto el.

[![Reclamaciones](/help/media/operations-v2/es-claims.png)](/help/media/operations-v2/es-claims.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
