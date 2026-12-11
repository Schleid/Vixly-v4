---
slug: customer-accounts
title: Suspender, reactivar, cerrar o bloquear a un cliente
summary: Cuando un cliente incumple sus condiciones o quiere irse: qué hace cada acción, quién puede hacerla y qué se le dice al cliente.
section: setting-up
order: 109
permissions: [ops.customers.manage, ops.customer_terms.manage]
conditions: []
routes: [/staff/settings/terms, /staff/settings/terms/acceptances]
related: [plan-modules]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerStatusPanel.razor
  - src/Operations/Vixly.Operations.Domain/Customers/OperationsCustomer.cs
  - src/Operations/Vixly.Operations.Web/Components/Settings/CustomerTermsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/CustomerTermsAcceptancesPage.razor
  - src/Operations/Vixly.Operations.Domain/CustomerTerms/OperationsCustomerTermsDocument.cs
updated: 2026-11-25
review: needs-review
---

Abra el cliente desde **Clientes**. Al final de la página, elija el cambio e indique un motivo. El motivo queda en el historial del cliente; el cliente recibe un correo de {brandName} sin él.

## Las acciones
- **Suspender**: el cliente no puede iniciar sesión ni enviar nuevos envíos. Puede elegir **Reactivar automáticamente el (opcional)**: la cuenta vuelve a estar activa sola ese día. Suspenda de nuevo para cambiar el día.
- **Reactivar**: termina una suspensión o reabre una cuenta cerrada.
- **Cerrar la cuenta**: para un cliente que se va o pide cerrarla. Se puede reabrir más tarde.
- **Bloquear (incumple las condiciones, definitivo)**: la cuenta nunca se puede reabrir, y el correo y el teléfono del cliente no pueden abrir una cuenta nueva con su empresa.

Solo el propietario y los administradores pueden bloquear a un cliente o reabrir una cuenta cerrada. Quienes gestionan clientes pueden suspender, reactivar y cerrar.

## Sus condiciones y su aviso de privacidad
Redáctelos en **Condiciones y privacidad**. Elija **Nueva versión**, un nombre de versión y **Empezar desde**: **El texto inicial** es una plantilla sencilla con los datos de su empresa. Es un punto de partida, no asesoramiento legal: pida a su abogado que lo revise. Sustituya cada punto marcado [[ … ]], redacte al menos el inglés y elija **Publicar**. Desmarque **Los clientes deben aceptar esta versión** para un cambio pequeño. Los clientes aceptan al registrarse, y las nuevas condiciones van primero en su próximo inicio de sesión; **Avisar a mis clientes activos por correo cuando entre en vigor** también les avisa por correo. La pestaña **Aceptaciones** lista cada cliente que aceptó: cuándo, cómo, la dirección IP y el navegador. Filtre por **Versión** (o **Todas las versiones**), busque un cliente y elija **Exportar CSV** para descargar lo que se muestra; cada exportación queda en el historial de actividad. Haga clic en una versión de la lista para leer el texto exacto que aceptó el cliente. Los clientes aceptan solo en el portal; su perfil muestra la versión aceptada, con un enlace para leerla. Una vez publicada, una versión no cambia, y su sitio web la muestra con un enlace al pie. Solo el personal autorizado a redactar las condiciones ve esta página: por defecto, el propietario y los administradores. Va con el portal de clientes: un plan sin portal no tiene **Condiciones y privacidad**.

## Qué pasa con el trabajo en curso
Los paquetes ya recibidos y los envíos ya pagados siguen su curso y se pueden retirar. A un cliente que no está activo no se le puede facturar a crédito: paga antes de que se entreguen sus mercancías.

## Bueno saber
- La página del cliente también muestra sus últimos envíos, con el estado de cada uno.
- Las cuentas de crédito se abren y se cambian desde **Crédito**, no desde la página del cliente.

## Ejemplo práctico
Para interrumpir temporalmente, abra estado, elija acción adecuada y motivo factual. Revise mensaje antes de confirmar. Para restaurar, reactive y compruebe estado sin volver a registrar.

## Si la siguiente acción no está disponible
Suspender, cerrar y prohibir difieren. No elija lo más fuerte por defecto. Envíos y obligaciones siguen; cambiar estado no reembolsa, liquida ni elimina bienes. No use otra cuenta.

## En esta pantalla
1. Nuevo estado Cerrar la cuenta Bloquear (incumple las condiciones, definitivo); 2. Motivo; 3. Cambiar el estado.

[![Suspender, reactivar, cerrar o bloquear a un cliente](/help/media/operations-v2/es-customer-accounts.png)](/help/media/operations-v2/es-customer-accounts.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
