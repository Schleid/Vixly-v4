---
slug: training-data
title: Datos de formación
summary: Cargue cuatro semanas de trabajo de práctica en una empresa de formación y restablézcala después de cada formación.
section: setting-up
order: 230
permissions: [ops.settings.edit]
conditions: [training_data]
routes: [/staff/settings/training-data]
related: [company-settings, setup-checklist]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/TrainingDataPage.razor
  - src/Operations/Vixly.Operations.Web/Hosting/Training/OperationsTrainingStory.cs
updated: 2026-12-10
review: needs-review
---

Los datos de formación llenan una empresa de formación de {brandName} con cuatro semanas de trabajo de práctica, para que cada aprendiz tenga con qué practicar en su puesto. Solo se ofrecen en el sitio de pruebas, para una empresa preparada para la formación, a sus administradores.

## Pasos
1. Invite a cada aprendiz como de costumbre y dele el rol del puesto que ocupará.
2. Abra **Datos de formación** y elija **Cargar datos de formación**. Tarda unos minutos; una barra muestra el avance y el tiempo restante aproximado. Mantenga la página abierta hasta el final: su sesión sigue abierta mientras tanto.
3. Anote los **Accesos al portal de clientes**: tres clientes ficticios con los que los aprendices entran al portal de clientes. Solo se muestran esta vez.
4. Al final de la formación, escriba la dirección de la empresa en **Dirección de la empresa** y elija **Restablecer los datos de formación**. Se quita el trabajo de los aprendices y se cargan de nuevo las cuatro semanas, con nuevas contraseñas del portal.

## Qué ocurre después
Cada área tiene datos: clientes en el mostrador, facturas por pagar y pagos por verificar, paquetes esperados en el muelle y uno retenido en la inspección, consolidados, un vuelo en camino y otro recién llegado al hub, paquetes por reenviar, retiros, una ruta de entrega a domicilio, notas de crédito y un envío de la empresa por aprobar, tickets, facturas de proveedores e informes. También hay rondas de recogida a domicilio, rutas de entrega con el recorrido del conductor, eventos en los envíos, las condiciones y avisos publicados por la empresa, y solicitudes sobre datos. Cada participante debe leer una vez el aviso al personal, en su primera página. Las personas y empresas son ficticias y sus correos terminan en .invalid, así que nunca se envía nada. La hoja del formador lista el teléfono de cada cliente ficticio y qué practicar con él. Un restablecimiento conserva las cuentas del personal, los roles, la marca, el sitio, las sucursales y los almacenes.

## Ejemplo práctico
Use solo la empresa de formación prevista. Cargar y reiniciar son distintos. Antes de reiniciar, lea confirmación e identificador: reemplaza trabajo de práctica y no sirve para operaciones reales. Use accesos según sus funciones de práctica.

## Si la siguiente acción no está disponible
Si la página indica módulos que faltan en el plan de la empresa, agréguelos primero al plan: la formación usa todas las áreas y no empieza sin ellos. Nunca reinicie empresa real para una captura. Si se interrumpe, lea etapa y resultado antes de repetir. Cargar no enseña tareas: recepción, inspección, caja y destino deben practicarse.

## En esta pantalla
1. Cargar datos de formación.

[![Datos de formación](/help/media/operations-v2/es-training-data.png)](/help/media/operations-v2/es-training-data.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
