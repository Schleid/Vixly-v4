using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsEvidence;

// =========================================================
// FILE: GetOperationsCustomerTermsEvidenceUseCase.cs
//
// PURPOSE:
// The signature or the scanned paper of a customer's acceptance (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Those who may see the acceptance; the file is read from the company's file store
// - The type comes from the file's first bytes
// =========================================================
public sealed class GetOperationsCustomerTermsEvidenceUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsFileStore _files;

    public GetOperationsCustomerTermsEvidenceUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsCustomerRepository customers, IOperationsFileStore files)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _files = files ?? throw new ArgumentNullException(nameof(files));
    }

    public async Task<GetOperationsCustomerTermsEvidenceResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCustomerTermsEvidenceRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsCustomerTermsEvidenceResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!OperationsCustomerTermsReaders.May(access))
        {
            return GetOperationsCustomerTermsEvidenceResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _customers.GetAsync(request.CustomerId, cancellationToken) is null)
        {
            return GetOperationsCustomerTermsEvidenceResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        if ((await _terms.ListForCustomerAsync(request.CustomerId, cancellationToken)).FirstOrDefault(item => item.Id == request.AcceptanceId) is not { EvidenceKey: { } key } accepted
            || await _files.ReadAsync(accepted.TenantId, key, cancellationToken) is not { Length: > 4 } content)
        {
            return GetOperationsCustomerTermsEvidenceResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        return GetOperationsCustomerTermsEvidenceResponse.Success(content, OperationsCustomerTermsEvidence.TypeOf(content) ?? "application/octet-stream");
    }
}
