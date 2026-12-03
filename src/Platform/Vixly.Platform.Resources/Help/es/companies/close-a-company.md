---
slug: close-a-company
title: Desactive una empresa
summary: Desactive una empresa después de revisar su cuenta y su estado actual.
section: companies
order: 43
permissions: [platform.tenants.deactivate]
conditions: []
routes: [/company-data/settings]
related: [company-page]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantLifecycle.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantMoves.cs
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantLifecyclePresenter.cs
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantDataExport.razor
  - src/Platform/Vixly.Platform.Web/Features/CompanyData/CompanyDataSettingsForm.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantDataDeletion.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantSummary.razor
updated: 2026-11-27
review: needs-review
---

Desactive una empresa cuando su cuenta de Vixly ya no deba permanecer activa. Esta acción se ofrece para empresas en borrador, pendientes, activas o suspendidas. Es distinta de una prohibición permanente.

## Pasos
1. Abra la empresa correcta y revise **Resumen**. Compare su identidad y su estado actual con la solicitud que está atendiendo.
2. Busque **Acceso y estado** y elija **Desactivar**. El panel solo ofrece cambios disponibles desde el estado actual.
3. Complete **Motivo**. Escriba una explicación objetiva y adecuada para el historial interno de la cuenta.
4. Elija **Desactivar** en el formulario de confirmación. Confirme su identidad cuando se solicite y espere el resultado antes de salir de la página.

## Qué ocurre después
La empresa pasa a desactivada y el cambio permanece en su historial. No describa esta acción como la eliminación de sus datos. Una reactivación posterior es una decisión independiente con su propia confirmación.

Si la acción no está disponible, recargue la ficha y compruebe su estado actual. Utilice **Cancelar** para salir de una confirmación sin terminar sin aplicar el cambio.

## Los datos de la empresa después del cierre
En los 30 días siguientes al fin de la cuenta, la empresa puede pedir todos sus datos. En la página de la empresa, **Exportación de datos** muestra las solicitudes; elija **Preparar una exportación de datos**. Operations prepara el archivo y envía un enlace de descarga al propietario registrado; el enlace funciona 7 días. La sección muestra después a quién se envió el enlace y hasta cuándo, o por qué falló. Usted nunca ve los datos ni el enlace. Una exportación a la vez.

Los días para pedir y la regla de pago están en **Datos de las empresas** (solo personal autorizado a gestionar los datos de las empresas). Con **Aplicar la regla de pago a las exportaciones y a la eliminación**, una empresa que debe dinero no obtiene exportación: **Preparar una exportación de datos** indica el importe adeudado, y los días para pedir cuentan entonces desde el día en que se salda la cuenta. Active la regla solo cuando las condiciones con las empresas lo prevean.

## Eliminar los datos
Con **Cerrar y eliminar empresas automáticamente** activado en **Datos de las empresas**, Control cierra una empresa abierta cuya suscripción terminó sin renovarse, tras los días elegidos. Cuando una empresa se cierra, se programa la eliminación de sus datos y su propietario recibe un correo, y luego un recordatorio antes de la eliminación. Con la regla de pago, una empresa que aún debe dinero espera el pago, pero no más allá de los días elegidos; después sus datos se eliminan en todo caso. En la página de la empresa, **Eliminación de datos** muestra las fechas y el estado de la eliminación. Para detenerla, por ejemplo ante una disputa, escriba un **Motivo de la retención** y elija **Retener**; **Levantar la retención** la deja continuar. Reabrir la empresa cancela la eliminación, mientras no haya empezado. Ese día, Operations elimina los registros y archivos de la empresa en segundo plano, y luego **Eliminación de datos** muestra **Eliminados el**, **Registros eliminados** y **Archivos eliminados**. En la hora siguiente, Control borra sus propios registros (**Registros de Control borrados**) y conserva solo lo que necesitan las facturas, los pagos y los impuestos. La empresa muestra entonces **Datos eliminados** y ya no se puede reabrir. Solo el personal autorizado a gestionar los datos de las empresas ve esta sección.
