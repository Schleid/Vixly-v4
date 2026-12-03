---
slug: insurance-setup
title: Insurance products and documents
summary: The insurance page brings together the policies, cover assignments and liability wording used by your company.
section: setting-up
order: 120
permissions: [ops.insurance.view]
conditions: []
routes: [/staff/insurance/]
related: [price-lists, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Insurance/InsurancePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Insurance/PolicyPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Insurance/PolicyDeclarationsPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/InsuranceProductsPanel.razor
updated: 2026-11-08
review: ok
---

The insurance page brings together the policies, cover assignments and liability wording used by {brandName}. Customer-facing insurance products and their premiums are configured on the charges page. Review both places before describing a product to a customer; a policy record alone is not a priced offer.

## Steps
1. Open **Insurance** and review **The company’s policies**. Open a policy to inspect its details and documents.
2. If editing controls are available, use **Add a policy** to record a policy and its supporting information.
3. Review **Cover sold to customers** and the policy selected under **Sits under**. Save changes only where the page allows them.
4. Review **Staff may change the insurance of an open shipment, when the customer accepts the terms** and the liability wording for each mode.
5. Use **Open the prices** to review the customer products and premiums on the charges page when that task is available.

## What happens next
Check policy dates, cover assignments and customer wording together. Uploading or recording documents does not itself sell insurance or add a premium to a shipment. Keep the company’s records accurate and use the product actually selected for the customer’s shipment when checking its insurance result.

## Declarations to the insurer
A customer-shipments policy that asks for monthly or quarterly declarations shows **Declarations to the insurer** on its page. Once a period has ended, prepare its declaration: it lists every insured shipment booked under the policy and not yet declared, with its certificate, route, declared value and premium, never the customer. Download it as a PDF or a CSV, send it to the insurer, then select **Mark as sent**. A shipment declared late goes on the next declaration.

## Worked example
Review the actual policy and its declarations before assigning a customer-facing cover product. Match the product's terms, premium method, eligibility and required document to the policy the company actually uses. Check its availability for the intended service and date, and inspect what a customer sees before staff sell that cover.

## If the next action is unavailable
A product name does not prove the goods are covered. Uploaded documents, policy details, product assignment and the customer's selected cover are distinct. A later claim must be reviewed against the recorded cover and evidence; do not assume that enabling an insurance option guarantees payment of every loss.

## On this screen
1. The company’s policies; 2. Cover sold to customers; 3. When the customer does not insure.

[![Insurance products and documents](/help/media/operations-v2/en-insurance-setup.png)](/help/media/operations-v2/en-insurance-setup.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
