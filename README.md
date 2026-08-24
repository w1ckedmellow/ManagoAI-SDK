# ManagoAI.Sdk

Result-based .NET Standard 2.0 client for the [Manago AI API](https://docs.manago.ai/). It targets .NET Framework and .NET Core consumers without using exceptions for normal validation, transport, HTTP, API, or JSON failures.

```csharp
var clientResult = ManagoClient.Create(new ManagoOptions
{
    Server = "app",
    ClientId = "your-client-id",
    ApiKey = "your-api-key",
    ApiSecret = "your-api-secret"
});

if (!clientResult.IsSuccess) return;

var result = await clientResult.Value.Contacts.UpsertAsync(new UpsertContactRequest
{
    Owner = "owner@example.com",
    Contact = new Contact { Email = "customer@example.com", Name = "Ada Lovelace" }
});
```

`Contacts`, `Tags`, `Email`, and `Sms` offer typed core calls. Every other JSON endpoint remains available now through `PostAsync<TResponse>(endpoint, request)`, using a path from `ManagoEndpoints` or a documented API path.

```csharp
var proxy = new WebProxy("http://proxy.example:8080");
var clientResult = ManagoClient.Create(options, proxy);

var response = await clientResult.Value.PostAsync<MyResponse>(
    "recommendation/lastViewed",
    new { contactId = "...", location = "shop" });
```

Pass a custom `HttpMessageHandler` to `Create` for advanced proxy, resilience, or observability behavior. The SDK does not dispose caller-provided handlers.

Run tests with `dotnet test` from the repository root.
