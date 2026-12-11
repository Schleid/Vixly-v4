---
slug: credit-accounts
title: Gestionar cuentas de crédito de clientes
summary: Las cuentas registran el crédito concedido a clientes de su empresa.
section: money
order: 70
permissions: [ops.customers.credit]
conditions: []
routes: [/staff/credit, /staff/credit/customers/{customerId:guid}, /staff/credit/charges]
related: [credit-settings, credit-contract, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditAccountsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditAccountPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditChargesPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Credit/GetOperationsCreditAccount/GetOperationsCreditAccountUseCase.cs
updated: 2026-11-11
review: needs-review
---

Las cuentas registran el crédito concedido a clientes de {brandName}. Abrir una cuenta no garantiza aceptar cualquier cargo futuro.

## Pasos
1. Abra **Cuentas de crédito** y encuentre la cuenta. Revise importes adeudados, disponibles y vencidos.
2. Para una nueva cuenta, verifique **Código de cliente**, indique el límite mostrado y **Plazo (días)**, luego **Abrir la cuenta**.
3. Abra una cuenta existente para revisar su posición, facturas, contrato y estado.
4. Para cambiar límite, plazo o estado, indique el motivo requerido y elija **Guardar**. Compruebe el resultado antes de continuar.
5. Utilice **Estado de cuenta (PDF)** si se ofrece. Resuelva cargos que superen el límite en la lista de decisiones de crédito.
6. Dirija los pagos de facturas cargadas al procedimiento de abono a cuenta; otro pago de factura no liquida esa cuenta.

## Qué sucede después
La configuración, el estado, el contrato y los límites siguen regulando los cargos. Marcar a un cliente para crédito sin abrir su cuenta no permite facturarle por sí solo.

## Ejemplo práctico
Antes de abrir para Ana, confirme código, límite aprobado y plazo de pago. Revise la firma del contrato actual en el portal antes de esperar cargar facturas. Después de un cargo, consulte adeudado, disponible y vencido, no solo el límite inicial. Para un exceso pendiente, revise la factura concreta y la posición antes de decidir.

## Si la siguiente acción no está disponible
Una cuenta activa puede rechazar cargos por crédito empresarial desactivado, contrato sin firmar, límite alcanzado u otra condición. Marcar al cliente para crédito sin cuenta no permite facturar. El pago utiliza la caja de cuentas; cambiar el límite no liquida la deuda.

## En esta pantalla
1. Límite (USD); 2. Plazo (días); 3. Estado Activa Suspendida Cerrada.

[![Gestionar cuentas de crédito de clientes](/help/media/operations-v2/es-credit-accounts.png)](/help/media/operations-v2/es-credit-accounts.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
