---
slug: email-settings
title: Ajustes de correo
summary: Envíe los correos a sus clientes desde su propia dirección, por su propio servidor de correo.
section: setting-up
order: 192
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/email]
related: [pickup-settings, delivery-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Mail/EmailSettingsPage.razor
updated: 2026-12-03
review: needs-review
---

Los ajustes de correo permiten a {brandName} enviar sus correos a los clientes desde su propia dirección, por ejemplo avisos@suempresa.com, por su propio servidor de correo. Sin ellos, los correos salen de la dirección de envío predeterminada. Los correos de inicio de sesión del personal usan siempre la dirección predeterminada, para que su equipo pueda entrar si su servidor deja de funcionar.

## Pasos
1. Abra **Correo**. En **Remitente**, indique en **Enviar desde** una dirección de su propio dominio y, si lo desea, **Nombre del remitente** y **Las respuestas van a**.
2. En **Servidor de correo**, indique **Servidor**, **Puerto**, **Usuario** y **Contraseña** que le da su proveedor, y marque **Usar una conexión segura (TLS)**. El puerto 587 es el habitual; el puerto 465 no es compatible.
3. Elija **Guardar**. Confirma con un código reciente. Sus correos siguen saliendo de la dirección predeterminada.
4. Elija **Enviar un correo de prueba**. La prueba llega a su propio correo. Si pasa, sus correos a los clientes salen de su dirección.

## Qué ocurre después
La página muestra los registros de envío de su dominio (SPF y DMARC). Si faltan, pida a su proveedor de dominio que los añada, o sus correos pueden llegar a spam. Microsoft 365 y Gmail piden una contraseña de aplicación en lugar de su contraseña habitual.

## Si su servidor deja de funcionar
Sus correos esperan; nada sale desde otra dirección. Los administradores reciben un correo y ven un aviso en cada página. Los correos en espera se intentan de nuevo cada 15 minutos y salen en orden cuando el servidor funciona. Los correos cuyo enlace o código caducó, y todo correo de más de 7 días, no se envían y aparecen en **Correos no enviados**. Mientras tanto, los clientes no reciben los correos de registro ni de contraseña: repare pronto el servidor y elija **Enviar un correo de prueba**.

## Dejar de usar su servidor
Elija **Dejar de usar mi servidor**: los correos vuelven a salir de la dirección predeterminada, incluidos los que esperan. Sus ajustes se guardan para más adelante.
