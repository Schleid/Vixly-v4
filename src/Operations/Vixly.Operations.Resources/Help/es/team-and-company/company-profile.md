---
slug: company-profile
title: Consultar los datos de su empresa
summary: La página contiene perfil y contactos de su empresa.
section: team-and-company
order: 60
permissions: [ops.company.view]
conditions: []
routes: [/staff/company, /staff/company/export]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/CompanyPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCompanyEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Components/Settings/DataExportPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDataExportEndpoints.cs
updated: 2026-11-26
review: needs-review
---

La página contiene perfil y contactos de {brandName}. El nombre legal sigue un procedimiento distinto de los datos ordinarios.

## Exportar los datos de la empresa
El propietario puede descargar todos los registros de la empresa. Abra **Exportar sus datos** en la página de la empresa y use **Preparar la exportación**. El archivo se prepara en segundo plano y un correo avisa cuando está listo; después use **Descargar la exportación**. El código del autenticador se pide de nuevo para iniciar y para descargar. El ZIP contiene un archivo CSV por tabla y un README que los explica; contraseñas, claves y archivos subidos no se incluyen. El archivo se elimina tras 7 días. El resto del personal no ve esta pestaña.

## Pasos
1. Abra **Empresa** y compruebe nombres legal y comercial.
2. Revise dirección, contactos, correo, teléfono, idioma y zona horaria.
3. Si se ofrece editar, corrija el perfil y elija **Guardar**. Verifique lo guardado.
4. Para el nombre legal, utilice el formulario ofrecido con nuevo nombre, motivo y prueba, luego **Enviar la solicitud**.
5. Revise el estado de la solicitud. Enviarla no significa aprobación.
6. Utilice **Retirar la solicitud** solo para una solicitud pendiente ofrecida que deba retirarse.

## Qué sucede después
El perfil ordinario puede guardarse directamente; el cambio legal espera revisión. Estos datos son distintos del nombre público y la identidad visual publicados en el sitio.

## Ejemplo práctico
Para dirección o nombre comercial, utilice los campos ofrecidos y compruebe lo guardado. Para nombre legal, indique nombre propuesto, motivo y prueba en la solicitud separada. Siga el estado sin suponer cambio inmediato al enviar.

## Si la siguiente acción no está disponible
Idioma y zona horaria afectan presentación y fechas: elíjalos deliberadamente. Identidad legal y nombre público del sitio son distintos. Una solicitud pendiente puede requerir revisión o retirada; repetir la prueba no significa aprobar.

## En esta pantalla
1. Nombre comercial; 2. Correo electrónico; 3. Teléfono (formato internacional, +…).

[![Consultar los datos de su empresa](/help/media/operations-v2/es-company-profile.png)](/help/media/operations-v2/es-company-profile.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
