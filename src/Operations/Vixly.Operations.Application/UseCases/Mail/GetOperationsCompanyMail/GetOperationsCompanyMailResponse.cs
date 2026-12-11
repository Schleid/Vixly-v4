using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.GetOperationsCompanyMail;

// =========================================================
// FILE: GetOperationsCompanyMailResponse.cs
//
// PURPOSE:
// The result of: shows Settings → Email: the company's own mail server, its state, the held emails and the domain's records (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsCompanyMailResponse
{
    private GetOperationsCompanyMailResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCompanyMailState State { get; private init; }

    public string? FromAddress { get; private init; }

    public string? FromName { get; private init; }

    public string? ReplyTo { get; private init; }

    public string? Host { get; private init; }

    public int Port { get; private init; }

    public bool UseTls { get; private init; }

    public string? UserName { get; private init; }

    public bool PasswordSet { get; private init; }

    public DateTimeOffset? StateUtc { get; private init; }

    public string? ProblemReason { get; private init; }

    public int Held { get; private init; }

    public IReadOnlyList<OperationsHeldEmailLine> Dropped { get; private init; } = Array.Empty<OperationsHeldEmailLine>();

    public OperationsDomainRecordsAnswer? Records { get; private init; }

    public bool CanEdit { get; private init; }

    public static GetOperationsCompanyMailResponse Success(OperationsCompanyMail? settings, int held, IReadOnlyList<OperationsHeldEmailLine> dropped, OperationsDomainRecordsAnswer? records, bool canEdit)
    {
        return new GetOperationsCompanyMailResponse { Succeeded = true, State = settings?.State ?? OperationsCompanyMailState.Off, FromAddress = settings?.FromAddress, FromName = settings?.FromName, ReplyTo = settings?.ReplyTo,
            Host = settings?.Host, Port = settings?.Port ?? 587, UseTls = settings?.UseTls ?? true, UserName = settings?.UserName, PasswordSet = settings is { PasswordProtected.Length: > 0 },
            StateUtc = settings?.StateUtc, ProblemReason = settings?.ProblemReason, Held = held, Dropped = dropped, Records = records, CanEdit = canEdit };
    }

    public static GetOperationsCompanyMailResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsCompanyMailResponse { Error = error };
    }
}
