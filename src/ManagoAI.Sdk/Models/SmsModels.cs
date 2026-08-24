using System.Collections.Generic;

namespace ManagoAI.Sdk.Models;

public sealed class MessagingChannelIntegration
{
    public string Channel { get; set; } = "SMS";
    public string IntegrationName { get; set; } = string.Empty;
}

public sealed class SendSmsRequest
{
    public string User { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<ContactSelector> Contacts { get; set; } = new List<ContactSelector>();
    public string? Sender { get; set; }
    public string? TemplateName { get; set; }
    public string? TextContent { get; set; }
    public List<MessagingChannelIntegration>? MessagingChannelIntegration { get; set; }
    public bool? ShortenLinks { get; set; }
    public long? ScheduleFor { get; set; }
    public bool? AllowDiacritics { get; set; }
}

public sealed class SendTransactionalSmsRequest
{
    public string User { get; set; } = string.Empty;
    public string Provider { get; set; } = "SMS_GATEWAY";
    public string IntegrationName { get; set; } = string.Empty;
    public string TemplateExternalId { get; set; } = string.Empty;
    public string Sender { get; set; } = string.Empty;
    public ContactSelector Contact { get; set; } = new ContactSelector();
    public bool? AllowDiacritical { get; set; }
    public bool? ShortenLinks { get; set; }
}

public sealed class SendSmsResponse : ApiResponse
{
    public long ConversationId { get; set; }
}
