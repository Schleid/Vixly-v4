using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.TestOperationsCompanyMail;

// =========================================================
// FILE: TestOperationsCompanyMailResponse.cs
//
// PURPOSE:
// The result of: sends a test email through the company's own mail server to the person asking; when it goes, the company's emails use that server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class TestOperationsCompanyMailResponse
{
    private TestOperationsCompanyMailResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    // Words of the refusal that come from outside (for example a mail server's answer), shown as they are.
    public string? Detail { get; private init; }

    public static TestOperationsCompanyMailResponse Success()
    {
        return new TestOperationsCompanyMailResponse { Succeeded = true };
    }

    public static TestOperationsCompanyMailResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new TestOperationsCompanyMailResponse { Error = error };
    }

    // The test did not go through: the server's own answer, shown after the refusal.
    public static TestOperationsCompanyMailResponse Refused(string detail)
    {
        return new TestOperationsCompanyMailResponse { Error = Vixly.Operations.Domain.Mail.OperationsCompanyMailErrors.TestFailed, Detail = detail };
    }
}
