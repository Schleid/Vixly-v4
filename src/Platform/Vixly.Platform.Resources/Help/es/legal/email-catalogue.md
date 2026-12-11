---
slug: email-catalogue
title: Revisar los correos que envía Vixly
summary: Lea el texto de cada correo y mensaje de texto en tres idiomas y registre su revisión.
section: legal
order: 30
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/emails]
related: [acceptances]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Legal/EmailCatalogueView.razor
  - src/Platform/Vixly.Platform.Infrastructure/Legal/PlatformEmailCatalogue.cs
updated: 2026-12-03
review: needs-review
---

Abra **Legal y cumplimiento** y luego **Catálogo de correos**. Lista cada correo y cada mensaje de texto que envía Vixly, de Control a las empresas y al personal de TechCrafters, y de Operations a los clientes y al personal de cada empresa. Cada entrada indica quién lo recibe y qué servidor lo envía: el servidor de correo de Vixly, o el de la empresa cuando lo ha configurado.

Abra una entrada para leer su texto en inglés, francés y español, exactamente como se publicó. Las palabras entre llaves representan datos que se completan al enviar, como el nombre de la empresa. Las líneas comunes, como el pie de cada correo de empresa, forman una entrada propia.

El texto no se cambia aquí. Forma parte de la aplicación y solo cambia con una nueva versión: pida cualquier cambio al equipo de desarrollo y revise el correo de nuevo cuando salga la versión.

## Pasos
1. Acote la lista con **Buscar**, la aplicación y **Revisión**, y luego seleccione **Aplicar**. Elija **Sin revisar** para ver lo que queda, o **Modificado desde la revisión** para ver los correos cuyo texto cambió después de su última revisión.
2. Abra una entrada y lea cada parte en cada idioma.
3. Escriba una **Nota de revisión** si quiere guardar una observación y luego seleccione **Marcar como revisado**. Confirma con su segundo factor.

## Qué pasa después
La revisión registra la fecha, su nombre, su nota y una huella de todo el texto. Cuando una versión cambia alguna parte en algún idioma, la huella deja de coincidir y la entrada muestra **Modificado desde la revisión** hasta que se revise de nuevo.

## Quién ve esta página
El rol **Legal** ve el catálogo y puede registrar revisiones. Revisar requiere el derecho de registrar el trabajo de cumplimiento; el botón está oculto sin ese derecho.
