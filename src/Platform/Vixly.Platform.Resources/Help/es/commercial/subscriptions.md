---
slug: subscriptions
title: Cambiar el plan y las licencias de una empresa
summary: Previsualice cambios y explique su aplicación, pago y renovación.
section: commercial
order: 20
permissions: [platform.subscriptions.view, platform.subscriptions.manage]
conditions: []
routes: [/subscriptions]
related: [company-page, licences-and-devices]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscription.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionForm.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantLimits.razor
  - src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionActions.razor
  - src/Platform/Vixly.Platform.Domain/Subscriptions/PlatformSubscription.cs
  - src/Platform/Vixly.Platform.Application/Messaging/PlatformSubscriptionBillingHandler.cs
updated: 2026-12-10
review: needs-review
---

La sección **Suscripción** de la empresa permite revisar o cambiar su plan Vixly. Compruebe la empresa, el plazo, la renovación, las licencias compradas y los dispositivos que las ocupan.

## Previsualizar un cambio del personal
1. Seleccione **Cambiar plan, plazo o licencias** cuando se ofrezca.
2. Elija **Plan**, **Plazo** y el total de **Licencias** deseado, no la cantidad que quiere añadir.
3. Seleccione **Vista previa**. Revise el cargo inmediato, el importe del siguiente período y la fecha efectiva. La vista previa no aplica el cambio.
4. Tras revisarlo, seleccione **Confirmar** y confirme su identidad si se solicita. Compruebe la suscripción guardada.

Un aumento admisible realizado por Control se aplica inmediatamente por el flujo del personal. Una reducción o cambio de plazo espera a la renovación. Consulte la vista previa; no prometa una fecha por el nombre del plan. Use **Cancelar el cambio programado** para mantener las condiciones actuales.

## Solicitudes desde Operations
El propietario y los administradores previsualizan sus cambios en Facturación, plan y licencias. Un aumento facturado ahora espera al pago de la factura antes de quedar utilizable. Si no se paga al vencer, el cambio se cancela. No pueden solicitar otro cambio mientras espera el pago. Distinga ese recorrido del cambio del personal descrito arriba.

## Reducciones y límites
Puede programarse una reducción aunque demasiados dispositivos sigan ocupando licencias. Deben liberarse realmente antes de renovar; las solicitudes pendientes siguen contando. Si no se cumple el objetivo, la reducción se cancela, continúa el plan actual y se avisa al Propietario.

Si se supera el límite vigente, se restringen nuevas licencias y dispositivos. Al renovar se eliminan las licencias sin uso que excedan el límite, pero las ocupadas siguen siendo facturables. Por ejemplo, ocho compradas, seis ocupadas y un límite de cinco dan seis licencias renovadas. Compruebe los límites particulares autorizados antes de aconsejar a la empresa; Operations muestra el límite efectivo sin su origen interno.

## Una versión más reciente del plan
Una empresa conserva la versión de su plan hasta su próxima renovación, aunque se publique una versión más reciente. Cuando la versión más reciente solo agrega módulos o sube límites, un miembro del personal con derecho a gestionar suscripciones puede darla ya: elija **Dar la versión más reciente ahora**, escriba el motivo y confirme su identidad. La empresa recibe al instante los nuevos módulos y límites (Operations los ve en menos de 5 minutos); su precio sigue igual hasta la renovación. No se envía factura ni correo; el historial de la suscripción lo registra. Cuando la versión más reciente quita un módulo o baja un límite de la empresa, la acción no se ofrece y el cambio espera a la renovación.

## Pruebas
La primera factura de una empresa se emite al empezar su prueba y vence el último día de la prueba. No se cobra nada antes, y la empresa conserva el uso completo de Operations hasta el vencimiento. Ampliar la prueba mueve el vencimiento; terminarla antes hace que la factura venza de inmediato. Un cambio hecho aquí durante la prueba mantiene la prueba y vuelve a emitir la factura por el nuevo importe. Cancelar durante la prueba anula la factura. Si la empresa paga por adelantado, su período pagado empieza igualmente al terminar la prueba. Si añade licencias por su cuenta durante la prueba, las paga de inmediato, y la prueba termina cuando esa factura está pagada.
