---
slug: credit-contract
title: El contrato de crédito y las firmas
summary: Suba su contrato de crédito en PDF; cada cliente lo firma en el portal antes de cualquier cargo.
section: setting-up
order: 161
permissions: [ops.customers.credit]
conditions: []
routes: []
related: [credit-settings, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditContractPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditSignaturePanel.razor
  - src/Operations/Vixly.Operations.Domain/Billing/OperationsCreditContract.cs
updated: 2026-11-11
review: needs-review
---

{brandName} abre una cuenta de crédito solo con un contrato firmado por el cliente. Usted sube su propio contrato; el cliente lo firma en el portal, normalmente en su teléfono, junto con una página de las condiciones de su cuenta (límite de crédito, condiciones de pago y, más adelante, la tasa de interés).

## Suba su contrato
1. Abra **Crédito** y luego **Contrato de crédito**.
2. Descargue un ejemplo en Word si necesita un punto de partida. Adáptelo con su abogado: es solo un ejemplo. Guárdelo como PDF.
3. Elija un PDF por cada idioma que use (inglés, francés, español), al menos uno. Cada archivo tiene hasta 10 MB y debe abrirse sin contraseña.
4. Para su primer contrato, marque la casilla si los clientes actuales también deben firmarlo; sus cuentas siguen funcionando mientras tanto. Para una versión posterior, marque la casilla solo para pedir a todos que firmen de nuevo; si no, la nueva versión se aplica a las cuentas nuevas.
5. Elija **Subir**. Cada subida es una nueva versión; las versiones anteriores y las copias firmadas nunca cambian.

## Cuando un cliente firma
- Una cuenta nueva muestra **Esperando la firma del cliente**. No se puede cargar nada hasta que el cliente firme. El cliente recibe un correo con un enlace y recordatorios a los 3 y 7 días.
- En el mostrador, la página de la cuenta muestra un código QR: el cliente lo escanea con su teléfono, inicia sesión en el portal y firma allí.
- Subir el límite o cambiar las condiciones espera la firma del cliente; la cuenta conserva sus condiciones firmadas mientras tanto. Bajar el límite se aplica de inmediato y también se envía a firmar.
- Una vez firmado, la página de la cuenta muestra quién firmó y cuándo, con la **Copia firmada (PDF)**: su contrato, las condiciones de la cuenta y una página de firma con la fecha, la hora, la dirección del dispositivo y el navegador. El cliente recibe la misma copia por correo.
- En **Crédito**, el enlace **Sin firmar** muestra las cuentas que aún esperan.

## Bueno saber
Una firma electrónica suele ser válida cuando la persona acepta firmar electrónicamente, tiene la clara intención de firmar y recibe una copia; estos pasos lo cubren. Esto no es asesoría legal: haga revisar su contrato por un abogado, sobre todo cualquier tasa de interés.

## Ejemplo práctico
Para una versión, suba PDF y decida si existentes deben firmar otra vez. Revise estado y copia firmada. Al subir límite o cambiar plazo, distinga propuesta pendiente de condiciones actualmente firmadas.

## Si la siguiente acción no está disponible
Subir no firma por el cliente. El personal no imita su firma. QR o enlace abre su proceso; no prueba aceptación.

## En esta pantalla
1. Inglés (PDF) EN; 2. Francés (PDF) FR; 3. Español (PDF) ES.

[![El contrato de crédito y las firmas](/help/media/operations-v2/es-credit-contract.png)](/help/media/operations-v2/es-credit-contract.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
