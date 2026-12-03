using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms;

// =========================================================
// FILE: GetOperationsPublicCustomerTermsUseCase.cs
//
// PURPOSE:
// Reads what the company's website shows of its terms and privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Anyone may read it: only versions in effect
// - Drafts and scheduled versions are never shown
// =========================================================
public sealed class GetOperationsPublicCustomerTermsUseCase
{
    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly TimeProvider _timeProvider;

    public GetOperationsPublicCustomerTermsUseCase(IOperationsCustomerTermsRepository terms, TimeProvider timeProvider)
    {
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsPublicCustomerTermsResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsPublicCustomerTermsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        OperationsCustomerTermsDocument? terms = await _terms.CurrentAsync(OperationsCustomerTermsKind.Terms, utcNow, cancellationToken);
        OperationsCustomerTermsDocument? privacy = await _terms.CurrentAsync(OperationsCustomerTermsKind.Privacy, utcNow, cancellationToken);
        OperationsCustomerTermsDocument? document = request.Kind switch
        {
            OperationsCustomerTermsKind.Terms => terms,
            OperationsCustomerTermsKind.Privacy => privacy,
            _ => null
        };

        return request.Kind is not null && document is null
            ? GetOperationsPublicCustomerTermsResponse.Failure(OperationsCustomerTermsErrors.NotFound)
            : GetOperationsPublicCustomerTermsResponse.Success(document, terms is not null, privacy is not null);
    }
}
