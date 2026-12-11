using Vixly.Operations.Application.Ports;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: SmtpOperationsCustomerMailer.cs
//
// PURPOSE:
// Sends customer account emails in the tenant brand and the customer language (Slice 2).
//
// RESPONSIBILITIES:
// - Pick the text of each kind; fill the name, company and link
//
// IMPORTANT NOTES:
// - Texts: email.customer.{kind}.subject and .body in OperationsText; never "Vixly"
// =========================================================
public sealed class SmtpOperationsCustomerMailer : IOperationsCustomerMailer
{
    private readonly OperationsMailSender _sender;

    public SmtpOperationsCustomerMailer(OperationsMailSender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    public Task SendAsync(OperationsCustomerMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);

        string kind = mail.Kind switch
        {
            OperationsCustomerMailKind.Verification => "verification",
            OperationsCustomerMailKind.AccountExists => "account_exists",
            OperationsCustomerMailKind.EmailNotAllowed => "email_not_allowed",
            OperationsCustomerMailKind.ParcelReceived => "parcel_received",
            OperationsCustomerMailKind.ParcelActionNeeded => "parcel_action_needed",
            OperationsCustomerMailKind.ParcelReminder => "parcel_reminder",
            OperationsCustomerMailKind.ParcelFinalNotice => "parcel_final_notice",
            OperationsCustomerMailKind.TicketAnswered => "ticket_answered",
            OperationsCustomerMailKind.PaymentNotReceived => "payment_not_received",
            OperationsCustomerMailKind.CreditStatement => "credit_statement",
            OperationsCustomerMailKind.ShipmentUpdate => "shipment_update",
            OperationsCustomerMailKind.ReadyForPickup => "ready_for_pickup",
            OperationsCustomerMailKind.PickupCode => "pickup_code",
            OperationsCustomerMailKind.PickupReminder => "pickup_reminder",
            OperationsCustomerMailKind.PickupFinalNotice => "pickup_final_notice",
            OperationsCustomerMailKind.OutForDelivery => "out_for_delivery",
            OperationsCustomerMailKind.OutForDeliveryCode => "out_for_delivery_code",
            OperationsCustomerMailKind.Quote => "quote",
            OperationsCustomerMailKind.AccountSuspended => "account_suspended",
            OperationsCustomerMailKind.AccountReactivated => "account_reactivated",
            OperationsCustomerMailKind.AccountClosed => "account_closed",
            OperationsCustomerMailKind.AccountBanned => "account_banned",
            OperationsCustomerMailKind.AccountSuspendedUntil => "account_suspended_until",
            OperationsCustomerMailKind.ClaimMessage => "claim_message",
            OperationsCustomerMailKind.ClaimDecided => "claim_decided",
            OperationsCustomerMailKind.AccountPayment => "account_payment",
            OperationsCustomerMailKind.CreditSignatureRequested => "credit_sign",
            OperationsCustomerMailKind.CreditSignatureReminder => "credit_sign_reminder",
            OperationsCustomerMailKind.CreditContractSigned => "credit_signed",
            OperationsCustomerMailKind.TermsChanged => "terms_changed",
            OperationsCustomerMailKind.PickupBooked => "door_pickup_booked",
            OperationsCustomerMailKind.PickupMoved => "door_pickup_moved",
            OperationsCustomerMailKind.PickupCancelled => "door_pickup_cancelled",
            OperationsCustomerMailKind.PickupOnTheWay => "door_pickup_on_the_way",
            OperationsCustomerMailKind.PickupCollected => "door_pickup_collected",
            OperationsCustomerMailKind.PickupMissed => "door_pickup_missed",
            OperationsCustomerMailKind.PickupReceived => "door_pickup_received",
            OperationsCustomerMailKind.PickupWithdrawn => "door_pickup_withdrawn",
            OperationsCustomerMailKind.DriverNearby => "driver_nearby",
            _ => "password_reset"
        };
        Dictionary<string, object> values = new(StringComparer.Ordinal)
        {
            ["name"] = mail.ToName,
            ["company"] = mail.CompanyName,
            ["link"] = mail.Link
        };

        return _sender.SendAsync(
            mail.ToAddress,
            mail.ToName,
            mail.CompanyName,
            mail.Language,
            text =>
            {
                // Slice 6C: values as they are, and keys worded in the customer's language.
                Dictionary<string, object> all = new(values, StringComparer.Ordinal);

                foreach ((string name, string value) in mail.Extra)
                {
                    all[name] = value;
                }

                foreach ((string name, string key) in mail.Worded)
                {
                    all[name] = text[key].Value;
                }

                return (VixlyText.Format(text, "email.customer." + kind + ".subject", all), VixlyText.Format(text, "email.customer." + kind + ".body", all));
            },
            cancellationToken,
            mail.Attachment,
            mail.Link,
            OperationsMailRoute.Company,
            KeptFor(mail.Kind),
            kind);
    }

    // Owner, 2026-12-03: how long a held email is still worth sending (a link or a code expires sooner); at most 7 days.
    public static TimeSpan KeptFor(OperationsCustomerMailKind kind) => kind switch
    {
        OperationsCustomerMailKind.PasswordReset => TimeSpan.FromHours(1),
        OperationsCustomerMailKind.AccountExists or OperationsCustomerMailKind.EmailNotAllowed => TimeSpan.FromHours(1),
        OperationsCustomerMailKind.Verification => TimeSpan.FromHours(24),
        OperationsCustomerMailKind.OutForDelivery or OperationsCustomerMailKind.OutForDeliveryCode or OperationsCustomerMailKind.PickupOnTheWay => TimeSpan.FromHours(12),
        OperationsCustomerMailKind.PickupCode => TimeSpan.FromDays(2),
        // A held "driver is N minutes away" email is pointless an hour later.
        OperationsCustomerMailKind.DriverNearby => TimeSpan.FromHours(1),
        _ => Vixly.Operations.Domain.Mail.OperationsCompanyMailLimits.KeptAtMost
    };
}
