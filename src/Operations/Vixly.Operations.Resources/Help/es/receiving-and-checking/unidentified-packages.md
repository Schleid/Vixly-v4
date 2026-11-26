---
slug: unidentified-packages
title: Identifique un paquete no anunciado
summary: Lea la etiqueta física y verifique el propietario antes de asignar una caja recibida.
section: receiving-and-checking
order: 30
permissions: [ops.parcels.assign]
conditions: []
routes: [/staff/parcels/unidentified]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/ParcelPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Parcels/UndeclaredLabelPanel.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsParcelEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Un paquete sin identificar llegó a {brandName} sin datos suficientes para reconocer al propietario. Estar en el almacén no demuestra quién puede reclamarlo. Utilice la etiqueta y las verificaciones ofrecidas en la ficha; un nombre parecido o un final de seguimiento similar no basta para asignarlo.

## Pasos
1. Abra la vista de paquetes sin identificar y busque la caja por su identificador de almacén o seguimiento.
2. Abra la ficha. Compare caja, etiqueta, almacén y ubicación antes de introducir datos.
3. Registre nombre, código de cliente y remitente visibles en la etiqueta mediante el formulario correspondiente. Guarde únicamente lo que figura realmente en ella.
4. En **Asignar a un cliente**, introduzca el código del cliente verificado. Lea **El cliente dio** y elija la prueba que se proporcionó realmente.
5. Compruebe otra vez cliente y paquete y elija **Asignar el paquete**.

## Qué ocurre después
Revise propietario, asociación al envío y retenciones restantes. Asignar propietario no sustituye la declaración del contenido ni las instrucciones del cliente. Si la prueba no basta, mantenga el paquete sin identificar y siga el procedimiento de investigación en lugar de adivinar su propietario.

## Ejemplo práctico
La etiqueta indica C00001 pero nadie anunció el seguimiento. Abra el paquete físico, copie nombre, código de casillero y remitente desde la etiqueta, y guarde. Antes de asignar, verifique la reclamación con una prueba ofrecida, como el seguimiento del transportista. Introduzca el código confirmado y la prueba aportada. Asignar cambia el propietario; guardar texto de etiqueta no lo cambia.

## Si la siguiente acción no está disponible
No atribuya propiedad por un nombre parecido ni por el seguimiento de otro cliente. Sin prueba, manténgalo sin identificar en su zona. Busque el paquete recibido antes de crear registros; un anuncio tardío no justifica recibir la misma caja dos veces.

## En esta pantalla
1. Código de cliente; 2. El número de rastreo del transportista; 3. Asignar el paquete.

[![Identifique un paquete no anunciado](/help/media/operations-v2/es-unidentified-packages.png)](/help/media/operations-v2/es-unidentified-packages.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
