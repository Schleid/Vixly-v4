using Vixly.Contracts.Operations.Billing;
using Vixly.Contracts.Operations.Internal;
using Vixly.Operations.Api.Internal;
using Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCardPayment;
using Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditAccount;
using Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditStatement;
using Vixly.Operations.Application.UseCases.Billing.GetMyOperationsInvoiceDocument;
using Vixly.Operations.Application.UseCases.Billing.GetMyOperationsZelleQr;
using Vixly.Operations.Application.UseCases.Billing.ListMyOperationsInvoices;
using Vixly.Operations.Application.UseCases.Billing.PayMyOperationsInvoice;
using Vixly.Operations.Application.UseCases.Billing.PayMyOperationsInvoiceByCard;
using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Api.Endpoints;

// =========================================================
// FILE: OperationsInternalInvoiceEndpoints.cs
//
// PURPOSE:
// The customer portal's invoice calls (Slice 5F, I-8).
//
// RESPONSIBILITIES:
// - List the customer's invoices with their approved credit notes
// - Send the PDF of an invoice or credit note
// - Slice 5F step 2b: the customer's credit account and its statement (K-8)
//
// IMPORTANT NOTES:
// - Customer scope only; every read checks ownership (S-3)
// =========================================================
public static class OperationsInternalInvoiceEndpoints
{
    public static IEndpointRouteBuilder MapOperationsInternalInvoiceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder invoices = endpoints.MapGroup("/internal/v1/customers/me/invoices")
            .WithMetadata(new OperationsInternalEndpointMetadata(OperationsCallerClaims.CustomerScope, true));

        invoices.MapGet("", async (HttpContext http, ListMyOperationsInvoicesUseCase useCase, CancellationToken cancellationToken) =>
        {
            ListMyOperationsInvoicesResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new ListMyOperationsInvoicesRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http) }, cancellationToken);

            return response.Succeeded
                ? Results.Ok(new CustomerInvoicesDto(response.Invoices.Select(invoice => new CustomerInvoiceDto(invoice.Id, invoice.Number,
                    invoice.Kind switch { OperationsInvoiceKind.Shipment => "shipment", OperationsInvoiceKind.Destination => "destination", OperationsInvoiceKind.DoorPickup => "door_pickup", _ => "order" }, invoice.Reference, invoice.IssuedOn, invoice.CurrencyCode, invoice.Total, invoice.CreditedTotal,
                    invoice.Owed, invoice.Status == OperationsInvoiceStatus.Voided,
                    response.CreditNotes.Where(note => note.InvoiceId == invoice.Id && note.Number is not null)
                        .Select(note => new CustomerCreditNoteDto(note.Id, note.Number!, note.DecidedOn ?? invoice.IssuedOn, note.Total)).ToList(),
                    invoice.PaymentState switch
                    {
                        OperationsPaymentState.Paid => "paid",
                        OperationsPaymentState.AwaitingConfirmation => "awaiting",
                        OperationsPaymentState.Voided => "voided",
                        OperationsPaymentState.OnAccount => "on_account",
                        OperationsPaymentState.AwaitingCredit => "awaiting_credit",
                        _ => "unpaid"
                    }))
                    .ToList(), response.CardOffered, response.ZelleOffered, response.BankTransferOffered))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        // Slice 5F step 4: pay an invoice by card on Stripe's page, then follow it.
        invoices.MapPost("/{invoiceId:guid}/card", async (HttpContext http, Guid invoiceId, CustomerCardStartBody body, PayMyOperationsInvoiceByCardUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            PayMyOperationsInvoiceByCardResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new PayMyOperationsInvoiceByCardRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http), InvoiceId = invoiceId, ReturnUrlPrefix = body?.ReturnUrlPrefix ?? string.Empty
            }, cancellationToken);
            return response.Succeeded ? Results.Ok(new CustomerCardStartDto(response.ChargeId)) : OperationsApiErrors.Problem(http, response.Error!);
        });

        // Owner, 2026-10-27: pay by Zelle or bank transfer; the customer reports it and the company confirms it in the bank.
        invoices.MapGet("/{invoiceId:guid}/pay/{method}", async (HttpContext http, Guid invoiceId, string method, PayMyOperationsInvoiceUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            PayMyOperationsInvoiceResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new PayMyOperationsInvoiceRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http), InvoiceId = invoiceId, Method = Method(method)
            }, cancellationToken);
            return response.Succeeded
                ? Results.Ok(new CustomerPayDto(response.InvoiceNumber, response.Memo, response.Amount, response.CurrencyCode, response.Text, response.Tag, response.Contact,
                    response.Name, response.HasQr))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        invoices.MapPost("/{invoiceId:guid}/pay/{method}", async (HttpContext http, Guid invoiceId, string method, CustomerPayReportBody body, PayMyOperationsInvoiceUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            PayMyOperationsInvoiceResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new PayMyOperationsInvoiceRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http),
                InvoiceId = invoiceId,
                Method = Method(method),
                Report = true,
                Reference = body?.Reference,
                TermsAccepted = body?.TermsAccepted == true,
                RequestKey = body?.RequestKey ?? Guid.Empty
            }, cancellationToken);
            return response.Succeeded
                ? Results.Ok(new CustomerPayReportDto(response.InvoiceNumber, response.PaymentNumber ?? string.Empty))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        invoices.MapGet("/zelle-qr", async (HttpContext http, GetMyOperationsZelleQrUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsZelleQrResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new GetMyOperationsZelleQrRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http) }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            http.Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
            return Results.Bytes(response.Content, response.ContentType);
        });

        invoices.MapGet("/card/{chargeId:guid}", async (HttpContext http, Guid chargeId, GetMyOperationsCardPaymentUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsCardPaymentResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new GetMyOperationsCardPaymentRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http), ChargeId = chargeId }, cancellationToken);
            return response.Succeeded
                ? Results.Ok(new CustomerCardPaymentDto(response.InvoiceId, response.InvoiceNumber, response.Status switch
                {
                    OperationsCardChargeStatus.Paid => "paid",
                    OperationsCardChargeStatus.PaidNotApplied => "paid_not_applied",
                    OperationsCardChargeStatus.Cancelled => "cancelled",
                    _ => "started"
                }, response.Amount, response.CurrencyCode, response.PageUrl, response.OnAccount, response.AccountPaymentId))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        invoices.MapGet("/{invoiceId:guid}/pdf", async (HttpContext http, Guid invoiceId, Guid? credit, GetMyOperationsInvoiceDocumentUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsInvoiceDocumentResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new GetMyOperationsInvoiceDocumentRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http), InvoiceId = invoiceId, CreditNoteId = credit
            }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(response.Content, "application/pdf", response.FileName);
        });

        // Slice 5F step 2b (K-8): the customer's own credit account and its statement.
        RouteGroupBuilder credit = endpoints.MapGroup("/internal/v1/customers/me/credit")
            .WithMetadata(new OperationsInternalEndpointMetadata(OperationsCallerClaims.CustomerScope, true));

        credit.MapGet("", async (HttpContext http, GetMyOperationsCreditAccountUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsCreditAccountResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new GetMyOperationsCreditAccountRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http) }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            DateOnly today = response.Today;
            return Results.Ok(response.Account is not { } account
                ? new CustomerCreditAccountDto(false, "none", 0m, response.TermsDays, response.CurrencyCode, 0m, 0m, 0m, Array.Empty<CustomerCreditItemDto>())
                : new CustomerCreditAccountDto(true, account.Status.ToString().ToLowerInvariant(), account.Limit, response.TermsDays, response.CurrencyCode, response.Position.Owed,
                    account.IsActive ? response.Position.Available : 0m, response.Position.Overdue,
                    response.Items.Select(item => new CustomerCreditItemDto(item.Id, item.Number, item.Reference, item.IssuedOn, item.DueOn, item.Owed, item.DueOn is { } due && due < today))
                        .ToList(),
                    response.Payments.Select(payment => new CustomerAccountPaymentDto(payment.Id, payment.Number, DateOnly.FromDateTime(payment.TakenUtc.UtcDateTime), payment.Total,
                        payment.Waiting)).ToList(),
                    response.Methods.Select(method => method switch
                    {
                        OperationsPaymentMethod.Card => "card",
                        OperationsPaymentMethod.Zelle => "zelle",
                        _ => "bank_transfer"
                    }).ToList(), account.AwaitsSignature, account.SignatureId is not null));
        });

        // The credit contract (owner, 2026-11-11, section 8): what to sign, signing, the contract and the signed copy.
        credit.MapGet("/signing", async (HttpContext http, Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditSigning.GetMyOperationsCreditSigningUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditSigning.GetMyOperationsCreditSigningResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http),
                new Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditSigning.GetMyOperationsCreditSigningRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http) },
                cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            Vixly.Operations.Application.Billing.OperationsCreditTermsSheet? sheet = response.Sheet;
            return Results.Ok(new CustomerCreditSigningDto(response.AwaitsSignature, sheet?.CompanyName ?? string.Empty, sheet?.CustomerName ?? string.Empty, sheet?.Limit ?? 0m,
                sheet?.TermsDays ?? 0, sheet?.CurrencyCode ?? string.Empty, sheet?.InterestRate, sheet?.InterestMinimum, sheet?.ContractVersion ?? 0, response.SignedUtc, response.HasSignedCopy));
        });

        credit.MapPost("/sign", async (HttpContext http, CustomerCreditSignBody body,
            Vixly.Operations.Application.UseCases.Billing.SignMyOperationsCreditContract.SignMyOperationsCreditContractUseCase useCase, CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.SignMyOperationsCreditContract.SignMyOperationsCreditContractResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http), new Vixly.Operations.Application.UseCases.Billing.SignMyOperationsCreditContract.SignMyOperationsCreditContractRequest
                {
                    SessionToken = OperationsInternalPackageEndpoints.Session(http), Agreed = body?.Agreed == true, TypedName = body?.TypedName
                }, cancellationToken);
            return response.Succeeded ? Results.Ok() : OperationsApiErrors.Problem(http, response.Error!);
        });

        credit.MapGet("/contract", async (HttpContext http, bool? signed,
            Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditDocument.GetMyOperationsCreditDocumentUseCase useCase, CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditDocument.GetMyOperationsCreditDocumentResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http), new Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditDocument.GetMyOperationsCreditDocumentRequest
                {
                    SessionToken = OperationsInternalPackageEndpoints.Session(http), Signed = signed == true
                }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(response.Content, "application/pdf", response.FileName);
        });

        // Credit accounts (owner, 2026-11-11, section 6): pay the account by Zelle or bank transfer (details, then the report), or by card; the receipts.
        credit.MapGet("/pay/{method}", async (HttpContext http, string method, decimal? amount, Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount.PayMyOperationsAccountUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount.PayMyOperationsAccountResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http), new Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount.PayMyOperationsAccountRequest
                {
                    SessionToken = OperationsInternalPackageEndpoints.Session(http), Method = Method(method), Amount = amount ?? 0m
                }, cancellationToken);
            return response.Succeeded
                ? Results.Ok(new CustomerPayDto(response.Memo, response.Memo, response.Amount, response.CurrencyCode, response.Text, response.Tag, response.Contact, response.Name, response.HasQr))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        credit.MapPost("/pay/{method}", async (HttpContext http, string method, CustomerAccountPayBody body,
            Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount.PayMyOperationsAccountUseCase useCase, CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount.PayMyOperationsAccountResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http), new Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount.PayMyOperationsAccountRequest
                {
                    SessionToken = OperationsInternalPackageEndpoints.Session(http),
                    Method = Method(method),
                    Amount = body?.Amount ?? 0m,
                    Report = true,
                    Reference = body?.Reference,
                    TermsAccepted = body?.TermsAccepted == true,
                    RequestKey = body?.RequestKey ?? Guid.Empty
                }, cancellationToken);
            return response.Succeeded
                ? Results.Ok(new CustomerPayReportDto(response.AccountPaymentId?.ToString("D") ?? string.Empty, response.PaymentNumber ?? string.Empty))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        credit.MapPost("/card", async (HttpContext http, CustomerAccountCardBody body,
            Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccountByCard.PayMyOperationsAccountByCardUseCase useCase, CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccountByCard.PayMyOperationsAccountByCardResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http), new Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccountByCard.PayMyOperationsAccountByCardRequest
                {
                    SessionToken = OperationsInternalPackageEndpoints.Session(http), Amount = body?.Amount ?? 0m, ReturnUrlPrefix = body?.ReturnUrlPrefix ?? string.Empty
                }, cancellationToken);
            return response.Succeeded ? Results.Ok(new CustomerCardStartDto(response.ChargeId)) : OperationsApiErrors.Problem(http, response.Error!);
        });

        credit.MapGet("/payments/{accountPaymentId:guid}/pdf", async (HttpContext http, Guid accountPaymentId,
            Vixly.Operations.Application.UseCases.Billing.GetMyOperationsAccountReceipt.GetMyOperationsAccountReceiptUseCase useCase, CancellationToken cancellationToken) =>
        {
            Vixly.Operations.Application.UseCases.Billing.GetMyOperationsAccountReceipt.GetMyOperationsAccountReceiptResponse response = await useCase.ExecuteAsync(
                OperationsInternalPackageEndpoints.Context(http), new Vixly.Operations.Application.UseCases.Billing.GetMyOperationsAccountReceipt.GetMyOperationsAccountReceiptRequest
                {
                    SessionToken = OperationsInternalPackageEndpoints.Session(http), AccountPaymentId = accountPaymentId
                }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(response.Content, "application/pdf", response.FileName);
        });

        credit.MapGet("/statement", async (HttpContext http, GetMyOperationsCreditStatementUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsCreditStatementResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new GetMyOperationsCreditStatementRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http) }, cancellationToken);

            if (!response.Succeeded)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(response.Pdf, "application/pdf", "statement.pdf");
        });

        return endpoints;
    }

    // The method in the address: zelle or bank_transfer; anything else is refused by the use case.
    private static OperationsPaymentMethod Method(string? method) => method switch
    {
        "zelle" => OperationsPaymentMethod.Zelle,
        "bank_transfer" => OperationsPaymentMethod.BankTransfer,
        _ => OperationsPaymentMethod.Cash
    };
}
