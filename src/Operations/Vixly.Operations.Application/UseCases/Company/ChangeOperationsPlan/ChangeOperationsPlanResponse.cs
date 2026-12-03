using Vixly.Operations.Application.Ports;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Company.ChangeOperationsPlan;

// =========================================================
// FILE: ChangeOperationsPlanResponse.cs
//
// PURPOSE:
// The quote of a previewed or confirmed plan change.
//
// RESPONSIBILITIES:
// - Report the quote or the refusal
//
// IMPORTANT NOTES:
// - Never thrown: an expected refusal is an Error
// =========================================================
public sealed class ChangeOperationsPlanResponse
{
    private ChangeOperationsPlanResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsPlanQuote? Quote { get; private init; }

    public static ChangeOperationsPlanResponse Success(OperationsPlanQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);

        return new ChangeOperationsPlanResponse { Succeeded = true, Quote = quote };
    }

    public static ChangeOperationsPlanResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ChangeOperationsPlanResponse { Error = error };
    }
}
