---
slug: legal-settings
title: Ajustes legales y correos enviados
summary: Decida si los clientes pueden registrarse antes de publicar su aviso de privacidad, fije el plazo de respuesta y lea cada correo enviado en su nombre.
section: team-and-company
order: 301
permissions: [ops.legal.view, ops.customer_terms.manage]
conditions: []
routes: [/staff/legal/settings, /staff/legal/emails]
related: [data-requests]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/LegalSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/LegalEmailsPage.razor
updated: 2026-12-03
review: needs-review
---

El capítulo Legal reúne lo que usa el abogado o el responsable de cumplimiento de {brandName}: **Condiciones y privacidad**, **Solicitudes sobre datos**, **Ajustes legales** y **Correos que enviamos**. El propietario da el rol Legal y cumplimiento a quien se ocupa de estos asuntos.

## Aviso de privacidad antes del registro
Decir a las personas cómo usa sus datos antes de recogerlos es lo habitual, y en muchos lugares una obligación legal. En **Ajustes legales**, la casilla **Los clientes solo pueden registrarse una vez publicado nuestro aviso de privacidad** hace que el portal rechace cuentas nuevas mientras no haya aviso publicado. Está marcada para las empresas nuevas. Una empresa que ya trabajaba sin ella la mantiene desmarcada hasta que decida el propietario, y el personal con el derecho legal o el de términos ve un recordatorio arriba de cada página hasta activarla. Cuando está marcada sin aviso publicado, el recordatorio dice que los clientes no pueden registrarse.

## Plazo de respuesta
**Días para responder una solicitud sobre datos** fija el plazo de cada nueva solicitud, 30 por defecto. Su abogado confirma el plazo adecuado para los países de sus clientes.

## Pasos
1. Abra **Ajustes legales**, marque o desmarque la casilla y fije los días.
2. Seleccione **Guardar** y confirme con su código.
3. Abra **Correos que enviamos** para leer cada correo y mensaje de texto enviado en nombre de su empresa, en inglés, francés y español, con el servidor que usa cada uno. El texto no se cambia aquí; pida a su proveedor si algo debe cambiar.
