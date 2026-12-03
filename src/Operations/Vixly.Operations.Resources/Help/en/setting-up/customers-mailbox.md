---
slug: customers-mailbox
title: Choose the customers’ mailbox
summary: The customer mailbox identifies the receiving address that your company gives its customers.
section: setting-up
order: 40
permissions: [ops.warehouses.manage]
conditions: []
routes: []
related: [branches-and-warehouses, shipping-services]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Editor/WarehouseFormPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Locations/SaveOperationsWarehouse/SaveOperationsWarehouseUseCase.cs
updated: 2026-10-25
review: ok
---

The customer mailbox identifies the receiving address that {brandName} gives its customers. Choose the warehouse deliberately: the address must be suitable for deliveries sent on a customer’s behalf. Marking a place for website display is a separate choice and does not by itself make it the customer mailbox.

## Steps
1. Open the locations list and select the warehouse you want customers to use.
2. Check its branch, full street address and contact information before changing the mailbox choice.
3. Review **Roles** and the receiving role. Confirm that the warehouse is meant to accept incoming packages.
4. Review **Accepting deliveries now** and select **Customers’ mailbox** when this is the intended mailbox. Read the hint beside that choice.
5. Choose **Save** and read the result.

## What happens next
Reopen the warehouse and check the recorded choice. Only one warehouse is the customer mailbox; selecting this one removes that choice from the previous warehouse. Review the customer-facing mailbox address before distributing delivery instructions. Changing warehouse information does not redirect packages already sent to an old address. Coordinate address changes with your company’s customer support and receiving team.

## Worked example
Choose the receiving warehouse whose real street address customers should give online sellers. Confirm street, suite, city, region, postal code, country and receiving contact information. Check the customer portal's mailbox display using a sample customer: the address identifies the receiving place, while that customer's mailbox code identifies whose box it is. Explain that the code must accompany the customer's name when ordering.

## If the next action is unavailable
Do not choose a destination pickup point as the overseas buying address merely because it is nearest the customer. A missing or wrong mailbox code can leave a received box unidentified. Changing the company's mailbox choice does not automatically redirect a package already ordered to the previous address.

## On this screen
1. Customers’ mailbox; 2. Street address; 3. City.

[![Choose the customers’ mailbox](/help/media/operations-v2/en-customers-mailbox.png)](/help/media/operations-v2/en-customers-mailbox.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
