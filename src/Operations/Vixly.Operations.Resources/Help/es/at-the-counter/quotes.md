---
slug: quotes
title: Prepare una cotización para un cliente
summary: Calcule ruta y paquetes y guarde la cotización del cliente correcto.
section: at-the-counter
order: 30
permissions: [ops.quotes.create]
conditions: []
routes: [/staff/quotes]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Charges/QuotesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/QuoteInputForm.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsQuotesEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Una cotización estima el trabajo de transporte ofrecido por {brandName}. No recibe mercancías, crea un envío pagado ni garantiza el precio después de medir. Utilice el destino real y la información disponible, distinguiendo una estimación de un envío terminado.

## Pasos
1. Abra **Cotizaciones**. Introduzca el código del cliente identificado; pueden aplicarse sus propios precios y guardarse la cotización.
2. Elija origen, destino, entrega y servicio. Compare todos los servicios ofrecidos únicamente si necesita esa comparación.
3. Introduzca peso, dimensiones, valor declarado y contenido en las unidades y moneda mostradas. Complete los tipos de artículos o extras correspondientes. Se omiten las filas sin peso.
4. Elija **Cotizar** y revise el cálculo del servicio deseado.
5. Cuando se ofrezca para ese cliente, revise el total preferente opcional, su motivo y el plazo de validez y elija **Guardar la cotización**.

## Qué ocurre después
Compruebe la cotización guardada y su validez. Utilice el PDF o envío al cliente después de verificar destinatario y contenido. Recalcule si cambian ruta o paquetes; una cotización antigua no demuestra que las cajas actuales se midieron o pagaron.

## Ejemplo práctico
Cotice una caja con peso y medidas reales, origen, destino, entrega y servicio. Identifique primero a Ana si corresponde su tarifa particular y guardar la cotización. Revise peso facturable, flete, extras, seguro y total calculado. Corrija cantidades de extras activados por declaración cuando lo exijan las mercancías. Guarde para Ana tras confirmar trayecto y contenido.

## Si la siguiente acción no está disponible
Una cotización no es paquete recibido, envío reservado ni factura pagada. Falta de tarifa, destino equivocado o lista del cliente pueden explicar importes inesperados. Revise datos y fecha efectiva antes de prometer el total. Cajas, mercancías o servicios reales pueden cambiar el precio final.

## En esta pantalla
1. Desde (lugar de entrega) Cualquier origen MIA · Miami receiving warehouse · Doral, US Port-au-Prince pickup po; 2. Hasta Port-au-Prince pickup point · Port-au-Prince, HT; 3. Servicio Todos los servicios ofrecidos.

[![Prepare una cotización para un cliente](/help/media/operations-v2/es-quotes.png)](/help/media/operations-v2/es-quotes.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
