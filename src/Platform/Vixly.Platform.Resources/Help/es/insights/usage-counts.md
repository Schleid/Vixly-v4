---
slug: usage-counts
title: Seguir los recuentos de uso
summary: Vea cuántos empleados, clientes y envíos tiene cada empresa, en cualquier periodo, y exporte las cifras.
section: insights
order: 10
permissions: [platform.usage.view]
conditions: []
routes: [/usage]
related: [trial-emails]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Usage/UsageView.razor
  - src/Platform/Vixly.Platform.Web/Endpoints/PlatformUsageEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Hosting/OperationsUsageCountsWorker.cs
updated: 2026-12-09
review: needs-review
---

Abra **Análisis** y luego **Uso**. La página muestra, para el periodo elegido, las cifras de todas las empresas juntas y una línea por empresa. Sirve para seguir las pruebas, ver cuándo una empresa supera su plan y conocer el tamaño de la plataforma.

Solo cifras. El sitio de cada empresa envía sus recuentos cada hora: empleados, invitaciones, empleados que entraron en los últimos 30 días, agentes socios y de soporte, clientes y envíos. Ningún nombre, correo ni otro detalle llega a Control, y la página no abre el expediente de la empresa.

## Qué significan las cifras
- **Empleados**, **Empleados activos** y **Clientes** son los del final del periodo; la cifra pequeña a su lado es la variación desde el inicio.
- **Clientes nuevos** y **Envíos** se suman en el periodo. Los envíos cancelados no cuentan.
- **Empresas** cuenta las empresas listadas: en prueba, activas, y las que empezaron o terminaron en el periodo.
- Una nota dice *Faltan recuentos de* un número de días cuando el sitio de una empresa estaba inactivo o sin conexión; los días que faltan llegan solos en las horas siguientes. *Sin recuento desde* significa que la empresa dejó de enviar.

## Pasos
1. Elija un periodo rápido como **Últimos 30 días** o **Este mes**, o indique **Desde** y **Hasta**.
2. Acote la lista con **Plan**, **Estado**, **País**, **Buscar**, **En prueba** o la casilla de la prueba que termina pronto, y seleccione **Aplicar**. Los totales y el gráfico siguen los filtros.
3. Elija una cifra encima del gráfico. Los periodos largos muestran una barra por semana o por mes.
4. Seleccione el título de una columna para ordenar la lista.
5. Seleccione **Exportar a CSV** para descargar las cifras y una línea por empresa. Cada exportación queda en la auditoría.

La dirección de la página guarda el periodo y los filtros: puede guardarla o enviarla a un colega que tenga el derecho.

## Recuento de clientes
Los clientes se cuentan solo cuando están en vigor las condiciones que anuncian estos recuentos. Hasta entonces las columnas de clientes quedan vacías. Una persona con el derecho de activarlo usa **Activar el recuento de clientes** arriba de la página; las empresas envían sus cifras de clientes en menos de una hora.

## Correos sobre las pruebas
El personal que tiene el derecho **Ver los recuentos de uso** también puede recibir correos sobre las empresas en prueba; vea *Recibir los correos sobre las pruebas*.

## Quién ve esta página
Quienes tienen el derecho **Ver los recuentos de uso**: los roles **Administrador**, **Técnico** y **Marketing**, y cualquier rol al que el administrador de TechCrafters se lo dé. El elemento del menú está oculto para los demás. Administrar empresas no da acceso a esta página, y esta página no da acceso al expediente de las empresas.
