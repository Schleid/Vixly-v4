namespace Vixly.Customer.Web.Operations;

// =========================================================
// FILE: CustomerTermsDueException.cs
//
// PURPOSE:
// Operations refused a call because the customer has new terms to accept (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the refusal to the portal’s pipeline, which shows the terms instead
//
// IMPORTANT NOTES:
// - Thrown only for a page request; the pipeline turns it into a redirect to /customer/terms
// =========================================================
public sealed class CustomerTermsDueException : Exception
{
    public const string Code = "ops.customer_terms.acceptance_required";

    public CustomerTermsDueException()
        : base("The customer has new terms to accept.")
    {
    }

    public CustomerTermsDueException(string message)
        : base(message)
    {
    }

    public CustomerTermsDueException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
