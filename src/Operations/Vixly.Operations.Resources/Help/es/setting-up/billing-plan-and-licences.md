---
slug: billing-plan-and-licences
title: Su plan y sus licencias
summary: Vea su plan y los dispositivos que tienen una licencia, compre licencias, cambie de plan, y libere o bloquee un dispositivo.
section: setting-up
order: 104
permissions: []
conditions: [owner_or_admin]
routes: [/staff/billing]
related: [licences-and-devices, plan-shipments, plan-modules]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/PlanPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/PlanChangeForms.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/DeviceDetailPage.razor
updated: 2026-11-19
review: ok
---

Abra **Empresa** y luego **Facturación, plan y licencias**. Solo el Propietario y los Administradores ven esta pestaña. Cada cambio pide su código de autenticación (o su contraseña, si {brandName} no exige uno).

## Su plan
La parte superior de la pestaña muestra su plan, su duración, cuándo se renueva, su precio por licencia, las licencias en uso y cuántas permite su plan.

## Comprar licencias
1. En **Comprar licencias**, escriba el número total de licencias que desea. No puede superar lo que permite su plan; para más, cambie a un plan mayor.
2. Seleccione **Ver el precio**. Verá lo que se factura ahora por el resto del periodo.
3. Escriba su código y seleccione **Confirmar el cambio**.
4. Pague la factura con **Pagar ahora**. Las nuevas licencias se pueden usar en cuanto se paga la factura. Si no se paga a su vencimiento, el cambio se cancela.

## Cambiar de plan
1. En **Cambiar de plan**, cada plan tiene su tarjeta. El suyo está marcado **Plan actual**; los más baratos antes de él están marcados **Inferior** y los más caros después **Superior**. En la tarjeta que desee, elija la duración y el número de licencias y seleccione el botón de la tarjeta para ver el precio.
2. Revise lo que ve antes de confirmar:
   - *Un plan mayor o más licencias* se factura ahora y se aplica una vez pagada su factura, como arriba.
   - *Un plan menor, menos licencias u otra duración* se aplica en su renovación. No se factura nada ahora.
3. Escriba su código y seleccione **Confirmar el cambio**.

Un cambio previsto para su renovación aparece arriba con su fecha. Para mantener su plan como está, seleccione **Cancelar el cambio previsto**.

## Menos licencias
Si más dispositivos tienen una licencia que el número al que pasa, solicite la liberación de los dispositivos de más antes de su renovación. Si aún tienen licencia en la renovación, el cambio se cancela, conserva su plan y el Propietario recibe un email.

## Liberar una licencia o bloquear un dispositivo
Una licencia solo se libera después de una revisión: usted la pide y la respuesta llega por email.
1. En **Licencias**, abra el dispositivo.
2. Para liberar su licencia, elija el motivo y seleccione **Solicitar liberación**. El dispositivo sigue funcionando y conserva su licencia hasta que se apruebe. Mientras espera, **Retirar la solicitud** la anula.
3. Si el dispositivo se perdió o lo robaron, seleccione **Bloquear**. Nadie puede iniciar sesión desde él desde ese momento. Su licencia sigue ocupada hasta que se apruebe la liberación.

## Bueno saber
- Si más dispositivos tienen una licencia de lo que permite su plan, la pestaña lo indica. Mientras no vuelva al límite, no se pueden comprar licencias ni añadir dispositivos nuevos. En su renovación, se facturan con ella las licencias que sigan en uso por encima del límite.
- Las facturas y los documentos de facturación están más abajo en la misma pestaña.

## Ejemplo
Tiene cinco licencias y necesita dos más. Introduzca siete como total, no dos. Revise la vista previa y pague la factura: previsualizar o confirmar no activa por sí solo la capacidad adicional de pago.
