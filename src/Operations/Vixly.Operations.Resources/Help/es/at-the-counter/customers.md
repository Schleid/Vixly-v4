---
slug: customers
title: Encuentre un cliente y lea su ficha
summary: Busque al cliente y confirme su identidad antes de consultar sus datos.
section: at-the-counter
order: 40
permissions: [ops.customers.view]
conditions: []
routes: [/staff/customers, /staff/customers/{customerId:guid}]
related: [workspace-at-a-glance, customer-accounts]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerListPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCustomerEndpoints.cs
updated: 2026-11-11
review: needs-review
---

La lista reúne las fichas de clientes disponibles para usted en {brandName}. Confirme la identidad antes de utilizar una ficha: nombres parecidos no significan que los resultados correspondan a la misma persona. Consulte contactos e información de cuenta solo para atender la solicitud correspondiente.

## Pasos
1. Abra **Clientes**. Introduzca nombre, correo, teléfono o código en **Nombre, correo, teléfono o código** y elija **Buscar**.
2. Compare nombre, código y contactos del resultado. Abra el cliente correcto en lugar del primer nombre parecido.
3. Lea el estado actual y los detalles de la ficha. Consulte envíos y paquetes esperados cuando esas secciones estén disponibles.
4. Utilice una modificación o acción de cuenta ofrecida después de confirmar la necesidad. Poder consultar una ficha no permite cambiar todos sus campos ni realizar cualquier acción.
5. Regrese a la lista o utilice **Borrar** para otra búsqueda.

## Qué ocurre después
Buscar no registra un cliente ni cambia una ficha existente. Si no hay resultados, compruebe la escritura y utilice teléfono, correo o código exactos proporcionados. Evite crear un duplicado tras una búsqueda de nombre infructuosa. En mostrador, utilice su búsqueda de clientes para continuar la visita física.

## Ejemplo práctico
Encuentre a Ana por código, teléfono o correo y compare nombre y contactos antes de abrir. Lea su estado y la sección de envío o cuenta correspondiente. Un resultado no permite editar todo el registro: utilice la sección ofrecida para corrección, factura, envío o crédito.

## Si la siguiente acción no está disponible
No cree un duplicado porque un filtro o teléfono incorrecto oculte el registro. Lista general y búsqueda exacta son herramientas distintas. Si falta una acción, siga la tarea ofrecida; no tome otra cuenta ni confunda suspensión con esperar verificación del correo.

## En esta pantalla
1. Detalles; 2. Paquetes entrantes; 3. Envíos.

[![Encuentre un cliente y lea su ficha](/help/media/operations-v2/es-customers.png)](/help/media/operations-v2/es-customers.png)

Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.
