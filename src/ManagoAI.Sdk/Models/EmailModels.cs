using System.Collections.Generic;

namespace ManagoAI.Sdk.Models;

public sealed class SendEmailRequest
{
    public string User { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public long Date { get; set; }
    public List<ContactSelector> Contacts { get; set; } = new List<ContactSelector>();
    public List<ContactSelector>? ExcludeContacts { get; set; }
    public bool? OnlyValidCoupons { get; set; }
    public string? CouponScenario { get; set; }
}

public sealed class SendTransactionalEmailRequest
{
    public string User { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public ContactSelector Contact { get; set; } = new ContactSelector();
    public string? Location { get; set; }
    public List<string>? ProductIds { get; set; }
    public bool? OnlyValidCoupons { get; set; }
    public string? CouponScenario { get; set; }
}

public sealed class SendEmailResponse : ApiResponse
{
    public string? ConversationId { get; set; }
}

public sealed class UpsertEmailRequest
{
    public string? EmailId { get; set; }
    public string EmailOwner { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Group { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string SenderAccountId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool? Shared { get; set; }
    public string? UtmCampaign { get; set; }
}

public sealed class UpsertEmailResponse : ApiResponse
{
    public string? EmailId { get; set; }
}

public sealed class SendConfirmationRequest
{
    public string Owner { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Tag { get; set; }
    public string? DoubleOptInLanguage { get; set; }
    public string? DoubleOptInEmailId { get; set; }
}

public sealed class SendConfirmationResponse : ApiResponse
{
    public bool ContactExists { get; set; }
    public string? ContactId { get; set; }
}
