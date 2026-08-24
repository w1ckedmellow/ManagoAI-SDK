using System.Collections.Generic;

namespace ManagoAI.Sdk.Models;

public sealed class UpsertContactRequest
{
    public string Owner { get; set; } = string.Empty;
    public Contact Contact { get; set; } = new Contact();
    public string? NewEmail { get; set; }
    public string? Province { get; set; }
    public string? Birthday { get; set; }
    public bool? ForceOptIn { get; set; }
    public bool? ForceOptOut { get; set; }
    public bool? ForcePhoneOptIn { get; set; }
    public bool? ForcePhoneOptOut { get; set; }
    public bool? Async { get; set; }
    public List<string>? Tags { get; set; }
    public List<string>? RemoveTags { get; set; }
    public Dictionary<string, string>? Properties { get; set; }
}

public sealed class UpsertContactResponse : ApiResponse
{
    public string? ContactId { get; set; }
    public string? ExternalId { get; set; }
}

public sealed class DeleteContactRequest
{
    public string Owner { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? ContactId { get; set; }
}

public sealed class HasContactRequest
{
    public string Owner { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public sealed class HasContactResponse : ApiResponse
{
    public bool Result { get; set; }
    public string? ContactId { get; set; }
}

public sealed class BatchContactRequest
{
    public string Owner { get; set; } = string.Empty;
    public List<ContactSelector> Contacts { get; set; } = new List<ContactSelector>();
}
