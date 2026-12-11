---
slug: acceptances
title: Comprobar quién aceptó los términos
summary: Consulte cada aceptación de los términos de servicio, encuentre las que faltan y exporte la lista.
section: legal
order: 20
permissions: [platform.legal.view]
conditions: []
routes: [/legal/acceptances]
related: [email-catalogue]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Legal/LegalAcceptancesView.razor
  - src/Platform/Vixly.Platform.Web/Endpoints/PlatformLegalEndpoints.cs
updated: 2026-12-03
review: needs-review
---

Abra **Legal y cumplimiento** y luego **Aceptaciones**. La lista muestra cada aceptación de los términos de servicio de Vixly por una empresa, la más reciente primero: la empresa, la versión y el idioma del archivo, cómo se aceptó, cuándo, quién la aceptó y la prueba guardada.

La prueba es lo que necesita en una disputa. La huella (SHA-256) identifica el archivo exacto que la empresa aceptó; abra la versión para descargar ese archivo. La dirección IP y el navegador son los de la persona que hizo clic. Un documento firmado aparece cuando el personal registró una aceptación en papel.

## Empresas sin aceptación
Un aviso en la parte superior lista las empresas que se registraron y están activas sin ninguna aceptación registrada. Ocurre cuando no se encontró la versión indicada en el registro, o su archivo en el idioma del propietario. El menú muestra cuántas hay junto a **Aceptaciones**. Pida al propietario que acepte los términos vigentes en Operations, o registre un documento firmado en la página de la empresa.

## Pasos
1. Acote la lista con **Buscar**, la versión y **Cómo**, y luego seleccione **Aplicar**.
2. Abra una versión para leer el archivo exacto aceptado.
3. Seleccione **Exportar a CSV** para descargar las mismas filas para sus registros. El archivo contiene nombres y direcciones IP, así que guárdelo con cuidado; cada exportación queda en el registro de auditoría.
4. Use **Registro de aceptaciones** para ver qué empresas aún deben aceptar la versión vigente y enviar recordatorios.

## Quién ve esta página
Quienes tienen el derecho de ver los documentos legales, incluido el rol **Legal**. La página está oculta para los demás.
