using System.Collections.Generic;

namespace ManagoAI.Sdk.Models;

public class ApiResponse
{
    public bool Success { get; set; }
    public List<string>? Message { get; set; }
}

public sealed class ContactSelector
{
    public string AddresseeType { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? OptValue { get; set; }
    public List<PersonalizationProperty>? Properties { get; set; }
}

public sealed class PersonalizationProperty
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class ContactAddress
{
    public string? StreetAddress { get; set; }
    public string? ZipCode { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}

public sealed class Contact
{
    public string? ContactId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Name { get; set; }
    public string? Company { get; set; }
    public string? ExternalId { get; set; }
    public string? State { get; set; }
    public ContactAddress? Address { get; set; }
}
