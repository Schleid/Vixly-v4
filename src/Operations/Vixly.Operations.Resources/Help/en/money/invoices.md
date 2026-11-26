---
slug: invoices
title: Find and read an invoice
summary: Invoices show what your company charged, what has been paid and what remains due.
section: money
order: 50
permissions: [ops.invoices.view]
conditions: []
routes: [/staff/invoices, /staff/invoices/{invoiceId:guid}]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoicesPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoicePage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Billing/GetOperationsInvoice/GetOperationsInvoiceUseCase.cs
updated: 2026-11-11
review: ok
---

Invoices show what {brandName} charged, what has been paid and what remains due. They refer to a shipment or supply order.

## Steps
1. Open **Invoices** and search using **Invoice, shipment or order number, customer code, name or phone**.
2. Choose **Find** and review any state filter before deciding no invoice exists.
3. Open the matching number. Compare customer, warehouse and shipment or order reference.
4. Read line descriptions, taxes, totals, payments and the amount still due. Distinguish pending payments from confirmed ones.
5. Use **Invoice PDF** to view the invoice document. Check the invoice number before sharing the document through your normal work process.
6. Use only the additional actions actually offered on the record; payment, credit and refund work each have separate guides.

## What happens next
An invoice view does not take money or release a package. The current balance and shipment conditions determine what can happen next.

## Worked example
Use Ana's shipment number to find its invoice, then compare the customer, warehouse, reference, freight and supplies lines, taxes, credits, payments and remaining balance. Open the PDF when a customer needs the issued document. If a credit note was later approved, review that separate document as well; the original invoice is a historical record of what was issued, not an editable draft to overwrite.

## If the next action is unavailable
Pending transfer money is not the same as confirmed paid money. A customer invoice and the company's subscription invoice belong to different areas. For a disputed charge, identify the exact line and correction required before starting a credit request. Downloading the invoice neither takes payment nor proves the goods were released.

## On this screen
1. Amount to credit, before tax; 2. Reason; 3. Ask for a credit note.

[![Find and read an invoice](/help/media/operations-v2/en-invoices.png)](/help/media/operations-v2/en-invoices.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
