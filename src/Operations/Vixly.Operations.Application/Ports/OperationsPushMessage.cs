using Vixly.Shared.Kernel.Localization;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsPushMessage.cs
//
// PURPOSE:
// One push notification to one staff phone (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Carry the token, the kind (its texts are push.{kind}.title and .body), the language, the values and the page it opens
//
// IMPORTANT NOTES:
// - The link is a path on the company's own staff site; never another company's
// =========================================================
public sealed record OperationsPushMessage(string Token, string Kind, LanguageCode Language, IReadOnlyDictionary<string, string> Values, string Link);
