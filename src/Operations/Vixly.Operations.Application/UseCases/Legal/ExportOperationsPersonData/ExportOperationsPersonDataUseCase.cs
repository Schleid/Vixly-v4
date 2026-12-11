using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.ExportOperationsPersonData;

// =========================================================
// FILE: ExportOperationsPersonDataUseCase.cs
//
// PURPOSE:
// Gives one customer's data as a ZIP of CSV files, for a data request (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor; the export is written to the record and the audit
// - Data only: files (photos, signatures) are not in the export yet
// =========================================================
public sealed class ExportOperationsPersonDataUseCase
{
    private readonly OperationsLegalDesk _legal;

    public ExportOperationsPersonDataUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<ExportOperationsPersonDataResponse> ExecuteAsync(OperationsAuthorizationContext context, ExportOperationsPersonDataRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.DataRequestsHandle, true, cancellationToken);

        if (refused is not null)
        {
            return ExportOperationsPersonDataResponse.Failure(refused);
        }

        if (await _legal.Requests.GetAsync(request.RequestId, cancellationToken) is not { } logged)
        {
            return ExportOperationsPersonDataResponse.Failure(OperationsPrivacyErrors.RequestNotFound);
        }

        byte[] content = await _legal.Person.ExportAsync(logged.CustomerId, request.Language ?? "en", request.CompanyName ?? string.Empty, _legal.UtcNow, cancellationToken);

        try
        {
            logged.Step(OperationsDataRequestStep.Exported, _legal.UtcNow);
            _legal.Requests.AddEntry(OperationsDataRequestEntry.Write(logged, OperationsDataRequestStep.Exported, "ZIP " + (content.Length / 1024).ToString(System.Globalization.CultureInfo.InvariantCulture) + " KB",
                view!.User.Id, _legal.UtcNow));
        }
        catch (DomainException exception)
        {
            _legal.Discard();
            return ExportOperationsPersonDataResponse.Failure(exception.Error);
        }

        _legal.Audit(view.User.Id, "ops.legal.person_exported", logged.Id, new { customer = logged.CustomerId, bytes = content.Length });
        return await _legal.SaveAsync(cancellationToken)
            ? ExportOperationsPersonDataResponse.Success(content, "person-data-" + _legal.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + ".zip")
            : ExportOperationsPersonDataResponse.Failure(OperationsPrivacyErrors.StepInvalid);
    }
}
