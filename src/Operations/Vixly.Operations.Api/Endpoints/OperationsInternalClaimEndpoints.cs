using Vixly.Contracts.Operations.Claims;
using Vixly.Contracts.Operations.Internal;
using Vixly.Contracts.Operations.Packages;
using Vixly.Operations.Api.Internal;
using Vixly.Operations.Application.UseCases.Claims.AttachMyOperationsClaimFile;
using Vixly.Operations.Application.UseCases.Claims.GetMyOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.ListMyOperationsClaims;
using Vixly.Operations.Application.UseCases.Claims.OpenMyOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.PrepareMyOperationsClaim;
using Vixly.Operations.Application.UseCases.Claims.WriteMyOperationsClaimMessage;
using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Api.Endpoints;

// =========================================================
// FILE: OperationsInternalClaimEndpoints.cs
//
// PURPOSE:
// The customer portal's claim calls (claims step 3; design approved by the owner, 2026-10-19; portal and emails agreed 2026-11-08).
//
// RESPONSIBILITIES:
// - List, prepare, open, read, answer and add files to the customer's own claims
// - Map each claim to what the customer may see
//
// IMPORTANT NOTES:
// - Customer scope only; every read checks ownership (S-3)
// - Never sent: internal notes, staff names, the reserve, recoveries, the insurer's details, files staff added
// - The customer's steps: received, waiting for you, under review (filed with the insurer included), decided, settled, closed
// =========================================================
public static class OperationsInternalClaimEndpoints
{
    public static IEndpointRouteBuilder MapOperationsInternalClaimEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder claims = endpoints.MapGroup("/internal/v1/customers/me/claims")
            .WithMetadata(new OperationsInternalEndpointMetadata(OperationsCallerClaims.CustomerScope, true));

        claims.MapGet("", async (HttpContext http, ListMyOperationsClaimsUseCase useCase, CancellationToken cancellationToken) =>
        {
            ListMyOperationsClaimsResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new ListMyOperationsClaimsRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http) }, cancellationToken);

            return response.Succeeded
                ? Results.Ok(new CustomerClaimsDto(response.Claims.Select(claim => new CustomerClaimSummaryDto(claim.Id, claim.Number, Status(claim.Status), Kind(claim.Kind),
                    response.ShipmentNumbers.TryGetValue(claim.ShipmentId, out string? number) ? number : string.Empty, claim.CreatedUtc)).ToList(),
                    response.MayOpen))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        claims.MapGet("/new/{shipmentId:guid}", async (HttpContext http, Guid shipmentId, PrepareMyOperationsClaimUseCase useCase, CancellationToken cancellationToken) =>
        {
            PrepareMyOperationsClaimResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new PrepareMyOperationsClaimRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http), ShipmentId = shipmentId }, cancellationToken);

            return response.Shipment is { } shipment
                ? Results.Ok(new CustomerClaimFormDto(shipment.Id, shipment.NumberForCustomer,
                    response.Parcels.Select(parcel => new CustomerChoiceDto(parcel.Id, parcel.Number ?? string.Empty, parcel.DeclaredContents)).ToList(), shipment.BookedCurrencyCode ?? string.Empty))
                : OperationsApiErrors.Problem(http, response.Error!);
        });

        claims.MapPost("", async (HttpContext http, CustomerClaimBody body, OpenMyOperationsClaimUseCase useCase, CancellationToken cancellationToken) =>
        {
            if (!Enum.TryParse(body.Kind, true, out OperationsClaimKind kind) || !Enum.IsDefined(kind) || int.TryParse(body.Kind, out _))
            {
                return OperationsApiErrors.Problem(http, OperationsClaimErrors.DetailsInvalid);
            }

            OpenMyOperationsClaimResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new OpenMyOperationsClaimRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http),
                ShipmentId = body.ShipmentId,
                ParcelId = body.ParcelId,
                Kind = kind,
                FoundOn = body.FoundOn,
                Description = body.Description,
                AmountClaimed = body.AmountClaimed,
                File = body.File,
                FileName = body.FileName,
                CommandKey = body.Key ?? string.Empty
            }, cancellationToken);

            return response.Succeeded ? Results.Ok(new CustomerClaimCreatedDto(response.ClaimId, response.Number)) : OperationsApiErrors.Problem(http, response.Error!);
        });

        claims.MapGet("/{claimId:guid}", async (HttpContext http, Guid claimId, GetMyOperationsClaimUseCase useCase, CancellationToken cancellationToken) =>
        {
            GetMyOperationsClaimResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http),
                new GetMyOperationsClaimRequest { SessionToken = OperationsInternalPackageEndpoints.Session(http), ClaimId = claimId }, cancellationToken);

            if (response.Claim is not { } claim)
            {
                return OperationsApiErrors.Problem(http, response.Error!);
            }

            return Results.Ok(new CustomerClaimDto(claim.Id, claim.Number, Status(claim.Status), Kind(claim.Kind), response.Shipment?.NumberForCustomer ?? string.Empty,
                response.Parcels.Select(parcel => parcel.Number ?? string.Empty).ToList(), claim.FoundOn, claim.Description, claim.AmountClaimed, claim.CurrencyCode, claim.CreatedUtc,
                claim.Status != OperationsClaimStatus.Closed,
                claim.Outcome is { } outcome ? new CustomerClaimDecisionDto(Outcome(outcome), claim.DecisionReason, claim.Deductible, claim.Reduction, claim.Offered, claim.DecidedUtc) : null,
                claim.SettlementMethod is { } method && claim.SettledAmount is { } paid ? new CustomerClaimSettlementDto(Method(method), paid, claim.SettledUtc) : null,
                claim.Entries.Where(entry => entry.Kind == OperationsClaimEntryKind.Message).Select(entry => new CustomerClaimMessageDto(entry.FromCustomer, entry.Text, entry.Utc)).ToList(),
                claim.Files.Where(file => file.FromCustomer).Select(file => new CustomerClaimFileDto(file.Name, file.Bytes, file.Utc)).ToList()));
        });

        claims.MapPost("/{claimId:guid}/messages", async (HttpContext http, Guid claimId, CustomerClaimReplyBody body, WriteMyOperationsClaimMessageUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            WriteMyOperationsClaimMessageResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new WriteMyOperationsClaimMessageRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http), ClaimId = claimId, Text = body.Message, CommandKey = body.Key ?? string.Empty
            }, cancellationToken);
            return response.Succeeded ? Results.NoContent() : OperationsApiErrors.Problem(http, response.Error!);
        });

        claims.MapPost("/{claimId:guid}/files", async (HttpContext http, Guid claimId, CustomerClaimFileBody body, AttachMyOperationsClaimFileUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            AttachMyOperationsClaimFileResponse response = await useCase.ExecuteAsync(OperationsInternalPackageEndpoints.Context(http), new AttachMyOperationsClaimFileRequest
            {
                SessionToken = OperationsInternalPackageEndpoints.Session(http), ClaimId = claimId, Content = body.Content, FileName = body.FileName, CommandKey = body.Key ?? string.Empty
            }, cancellationToken);
            return response.Succeeded ? Results.NoContent() : OperationsApiErrors.Problem(http, response.Error!);
        });

        return endpoints;
    }

    // The customer's view of the steps: filing with the insurer is the company's business.
    private static string Status(OperationsClaimStatus status) => status switch
    {
        OperationsClaimStatus.Open => "received",
        OperationsClaimStatus.WaitingForCustomer => "waiting_for_you",
        OperationsClaimStatus.Decided => "decided",
        OperationsClaimStatus.Settled => "settled",
        OperationsClaimStatus.Closed => "closed",
        _ => "under_review"
    };

    private static string Kind(OperationsClaimKind kind) => kind.ToString().ToLowerInvariant();

    private static string Outcome(OperationsClaimOutcome outcome) => outcome switch
    {
        OperationsClaimOutcome.AcceptedInFull => "accepted",
        OperationsClaimOutcome.Denied => "denied",
        _ => "partly_accepted"
    };

    private static string Method(OperationsClaimSettlementMethod method) => method switch
    {
        OperationsClaimSettlementMethod.CreditOnAccount => "credit_on_account",
        OperationsClaimSettlementMethod.Refund => "refund",
        _ => "other"
    };
}
