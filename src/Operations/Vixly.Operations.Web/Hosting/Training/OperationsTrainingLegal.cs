using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsCustomerTerms;
using Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsStaffDocument;
using Vixly.Operations.Application.UseCases.CustomerTerms.PublishOperationsCustomerTermsDocument;
using Vixly.Operations.Application.UseCases.CustomerTerms.SaveOperationsCustomerTermsDraft;
using Vixly.Operations.Application.UseCases.CustomerTerms.StartOperationsCustomerTermsDraft;
using Vixly.Operations.Application.UseCases.Legal.AddOperationsDataRequestStep;
using Vixly.Operations.Application.UseCases.Legal.ExportOperationsPersonData;
using Vixly.Operations.Application.UseCases.Legal.LogOperationsDataRequest;
using Vixly.Operations.Application.UseCases.Legal.SaveOperationsLegalSettings;
using Vixly.Operations.Application.UseCases.Legal.SaveOperationsRetention;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingLegal.cs
//
// PURPOSE:
// The training company's legal side (owner, 2026-12-03): what the Legal chapter and the terms pages show trainees.
//
// RESPONSIBILITIES:
// - Keeping data and the legal settings (privacy notice before sign-up, the answer period)
// - The customer terms, privacy notice, staff notice, partner agreement, Zelle terms and waybill conditions, started from the templates and published
// - The fictional staff read the staff notice; the support agent and the partner's agent accept the agreement
// - The portal customers accept the terms online (customers accept on the portal only, owner 2026-11-26); a second version waits as a draft
// - Two data requests: one answered with an export and closed, one open
//
// IMPORTANT NOTES:
// - English only, like the rest of the company (owner, 2026-11-06): the French and Spanish texts the templates start with are cleared
// - Every open point of a template gets the training company's answer below; one left over stops the load with its words
// - Published versions are never changed: a company that already has a version (from an earlier load or the update that brought versions) gets the next number
// =========================================================
public sealed class OperationsTrainingLegal
{
    private const string Manager = "claire";

    // The training company's answers to the templates' open points (the text inside the brackets).
    private static readonly IReadOnlyDictionary<string, string> Answers = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["13 or 16, as your law requires"] = "16",
        ["Optional: keep the next point only if you return, sell or dispose of abandoned packages, then delete this note"] = string.Empty,
        ["amount per pound or kilogram, or per package"] = "US$ 4 per pound",
        ["consequences agreed in your contract"] = "The partner answers for its agents as its contract with us says.",
        ["liability limit per kilogram or per shipment"] = "US$ 20 per kilogram",
        ["liability limit per package or per shipment"] = "US$ 100 per package",
        ["list any other item your company refuses or accepts only with conditions"] = "Lithium batteries travel only inside the device they power.",
        ["number of days"] = "60",
        ["period"] = "two years",
        ["the law and the courts that apply"] = "the laws of the State of Florida and the courts of Broward County",
        ["the law that applies to personal data in your country, and any authority customers can complain to"] =
            "The privacy laws of the State of Florida apply. You may also complain to the consumer protection office of your state.",
        ["what happens if a payment is sent to the wrong account or for the wrong amount"] =
            "A payment sent to the wrong account or for the wrong amount is yours to recover from your bank; we credit only what reaches our account.",

        // A company detail the brand settings leave empty on a training company (fictional, like its customers).
        ["email"] = "hello@" + OperationsTrainingSteps.Domain,
        ["phone"] = "+1 305 555 0100"
    };

    private static readonly Regex OpenPoint = new(@"\[\[\s*(?<text>.*?)\s*\]\]", RegexOptions.Compiled | RegexOptions.Singleline);

    private readonly OperationsTrainingSteps _steps;

    public OperationsTrainingLegal(OperationsTrainingSteps steps)
    {
        _steps = steps ?? throw new ArgumentNullException(nameof(steps));
    }

    public Guid Terms { get; private set; }

    // Day 28: the periods, the settings and every document the company publishes.
    public async Task SetUpAsync(CancellationToken ct)
    {
        await _steps.SteppedUpAsync(Manager, ct);
        await _steps.Use<SaveOperationsRetentionUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsRetentionRequest
        {
            ClosedAccounts = 24, Photos = 12, Conversations = 24, TextLog = 6, Confirmed = true
        }, ct), "keeping data"));
        await _steps.Use<SaveOperationsLegalSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsLegalSettingsRequest
        {
            PrivacyBeforeSignUp = true, DataRequestDays = 30
        }, ct), "legal settings"));

        Terms = await PublishAsync(OperationsCustomerTermsKind.Terms, true, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.Privacy, false, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.StaffNotice, false, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.PartnerAgreement, false, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.ZelleTerms, false, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.WaybillAir, false, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.WaybillOcean, false, null, ct);
        await PublishAsync(OperationsCustomerTermsKind.WaybillGround, false, null, ct);
    }

    // The fictional staff have read the notice; the support agent and the partner's agent accepted the agreement first (owner, 2026-12-03).
    public async Task StaffReadAsync(IEnumerable<string> staff, IEnumerable<string> agents, CancellationToken ct)
    {
        Guid notice = await PublishedAsync(OperationsCustomerTermsKind.StaffNotice, ct);
        Guid agreement = await PublishedAsync(OperationsCustomerTermsKind.PartnerAgreement, ct);

        foreach (string agent in agents)
        {
            await AcceptStaffAsync(agent, agreement, ct);
        }

        foreach (string person in staff)
        {
            await AcceptStaffAsync(person, notice, ct);
        }
    }

    // Two weeks ago: the Zelle wording changed, so payments before and after show different versions.
    public Task NewZelleTermsAsync(CancellationToken ct) =>
        PublishAsync(OperationsCustomerTermsKind.ZelleTerms, false,
            "- Send the exact amount of the invoice to the Zelle details shown, and put the invoice number in the memo.\n"
            + "- A payment counts once our finance team sees it in our account, usually the next business morning.\n"
            + "- A payment sent to the wrong account or for the wrong amount is yours to recover from your bank; we credit only what reaches our account.\n"
            + "- Zelle payments cannot be cancelled once sent.", ct);

    // The portal customers accept online: customers accept on the portal only (owner, 2026-11-26).
    public async Task AcceptancesAsync(IReadOnlyList<string> portalSessions, CancellationToken ct)
    {
        foreach (string session in portalSessions)
        {
            await _steps.Use<AcceptMyOperationsCustomerTermsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(
                Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(_steps.Tenant),
                new AcceptMyOperationsCustomerTermsRequest { SessionToken = session, DocumentId = Terms, Language = "en" }, ct), "terms accepted online"));
        }
    }

    // A second version of the terms waits as a draft: a change to the storage days, not published yet.
    public async Task DraftAsync(CancellationToken ct)
    {
        Guid draft = await StartAsync(OperationsCustomerTermsKind.Terms, OperationsCustomerTermsStart.Copy, ct);
        string body = await _steps.Query(context => context.CustomerTermsDocuments.AsNoTracking().Where(item => item.Id == draft).Select(item => item.BodyEn!).SingleAsync(ct));
        await SaveAsync(draft, "en", body.Replace(" 60 days", " 45 days", StringComparison.Ordinal), true, "Packages are now kept 45 days before they count as abandoned.", ct);
    }

    // Ana asked for a copy of her information: exported, answered, closed. Tony asks to be forgotten: open, due in a few days.
    public async Task DataRequestsAsync(string answered, string open, DateOnly answeredOn, DateOnly openOn, CancellationToken ct)
    {
        await _steps.SteppedUpAsync(Manager, ct);
        Guid first = await LogAsync(answered, OperationsDataRequestKind.See, answeredOn, "Asked by email for a copy of everything we hold about her.", ct);
        await _steps.Use<ExportOperationsPersonDataUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new ExportOperationsPersonDataRequest
        {
            RequestId = first, Language = "en", CompanyName = null
        }, ct), "data request export"));
        await StepAsync(first, OperationsDataRequestStep.Answered, "Sent the export to her email address on file.", ct);
        await StepAsync(first, OperationsDataRequestStep.Closed, "Nothing more asked.", ct);
        Guid second = await LogAsync(open, OperationsDataRequestKind.Delete, openOn, "Called the office: wants his account and details deleted.", ct);
        await StepAsync(second, OperationsDataRequestStep.Note, "Identity checked by phone (customer code and last shipment).", ct);
    }

    private async Task<Guid> PublishAsync(OperationsCustomerTermsKind kind, bool acceptance, string? body, CancellationToken ct)
    {
        Guid draft = await StartAsync(kind, body is null ? OperationsCustomerTermsStart.Template : OperationsCustomerTermsStart.Copy, ct);
        OperationsCustomerTermsDocument document = await _steps.Query(context => context.CustomerTermsDocuments.AsNoTracking().SingleAsync(item => item.Id == draft, ct));
        await SaveAsync(draft, "en", Answer(body ?? document.BodyEn ?? string.Empty, kind, _steps.Website), acceptance, null, ct);

        foreach (string language in new[] { "fr", "es" })
        {
            await SaveAsync(draft, language, string.Empty, acceptance, null, ct);
        }

        await _steps.Use<PublishOperationsCustomerTermsDocumentUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new PublishOperationsCustomerTermsDocumentRequest { DocumentId = draft, EmailCustomers = false }, ct), "publish " + kind));
        return draft;
    }

    private Task<Guid> StartAsync(OperationsCustomerTermsKind kind, OperationsCustomerTermsStart from, CancellationToken ct) =>
        _steps.Use<StartOperationsCustomerTermsDraftUseCase, Guid>(async useCase =>
        {
            int versions = await _steps.Query(context => context.CustomerTermsDocuments.AsNoTracking().CountAsync(item => item.Kind == kind, ct));
            StartOperationsCustomerTermsDraftResponse response = await useCase.ExecuteAsync(_steps.As(Manager), new StartOperationsCustomerTermsDraftRequest
            {
                Kind = kind, Version = (versions + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), From = from, Website = _steps.Website
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "start " + kind);
            return response.DocumentId;
        });

    private async Task SaveAsync(Guid document, string language, string body, bool acceptance, string? summary, CancellationToken ct)
    {
        string version = await _steps.Query(context => context.CustomerTermsDocuments.AsNoTracking().Where(item => item.Id == document).Select(item => item.Version).SingleAsync(ct));
        await _steps.Use<SaveOperationsCustomerTermsDraftUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsCustomerTermsDraftRequest
        {
            DocumentId = document, Version = version, AcceptanceRequired = acceptance, EffectiveDate = null, Language = language, Body = body, Summary = summary
        }, ct), "save " + language));
    }

    private Task<Guid> PublishedAsync(OperationsCustomerTermsKind kind, CancellationToken ct) =>
        _steps.Query(context => context.CustomerTermsDocuments.AsNoTracking().Where(item => item.Kind == kind && item.Status == OperationsCustomerTermsStatus.Published)
            .OrderByDescending(item => item.PublishedUtc).Select(item => item.Id).FirstAsync(ct));

    private Task AcceptStaffAsync(string person, Guid document, CancellationToken ct) =>
        _steps.Use<AcceptMyOperationsStaffDocumentUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(person),
            new AcceptMyOperationsStaffDocumentRequest { DocumentId = document, Language = "en", ClientIp = null, UserAgent = "Training data" }, ct), "staff document " + person));

    private Task<Guid> LogAsync(string customer, OperationsDataRequestKind kind, DateOnly receivedOn, string details, CancellationToken ct) =>
        _steps.Use<LogOperationsDataRequestUseCase, Guid>(async useCase =>
        {
            LogOperationsDataRequestResponse response = await useCase.ExecuteAsync(_steps.As(Manager), new LogOperationsDataRequestRequest
            {
                Customer = customer, Kind = kind, ReceivedOn = receivedOn, Details = details
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "data request");
            return response.RequestId;
        });

    private Task StepAsync(Guid request, OperationsDataRequestStep step, string? note, CancellationToken ct) =>
        _steps.Use<AddOperationsDataRequestStepUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new AddOperationsDataRequestStepRequest { RequestId = request, Step = step, Note = note }, ct), "data request " + step));

    // Each open point gets the training company's answer; one with no answer stops the load and names it.
    private static string Answer(string body, OperationsCustomerTermsKind kind, string? website)
    {
        string text = OpenPoint.Replace(body, match => Answers.TryGetValue(match.Groups["text"].Value, out string? answer)
            ? answer
            : match.Groups["text"].Value == "website" && website is not null
            ? website
            : throw new OperationsTrainingStopped("open point in " + kind + ": " + match.Groups["text"].Value, "markers_left"));
        return Regex.Replace(text, @"\n[ \t]*\n[ \t]*\n+", "\n\n");
    }
}
