using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ManagoAI.Sdk.Models;
using Xunit;

namespace ManagoAI.Sdk.Tests;

public sealed class ManagoClientTests
{
    [Fact]
    public async Task PostAsync_adds_authentication_and_deserializes_response()
    {
        var handler = new StubHandler("{\"success\":true,\"contactId\":\"contact-1\"}");
        var clientResult = ManagoClient.Create(ValidOptions(), handler);

        var result = await clientResult.Value!.Contacts.UpsertAsync(new UpsertContactRequest
        {
            Owner = "owner@example.test",
            Contact = new Contact { Email = "contact@example.test" }
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("contact-1", result.Value!.ContactId);
        Assert.Equal("contact/upsert", handler.RequestUri!.AbsolutePath.TrimStart('/').Replace("api/", ""));
        using var document = JsonDocument.Parse(handler.Body!);
        Assert.Equal("client-id", document.RootElement.GetProperty("clientId").GetString());
        Assert.Equal("api-key", document.RootElement.GetProperty("apiKey").GetString());
        Assert.Equal("owner@example.test", document.RootElement.GetProperty("owner").GetString());
        Assert.Equal("contact@example.test", document.RootElement.GetProperty("contact").GetProperty("email").GetString());
        Assert.Equal("d83f07a10478b77f24b8d0e786608065ffcc8a70", document.RootElement.GetProperty("sha").GetString());
        Assert.True(document.RootElement.TryGetProperty("requestTime", out _));
    }

    [Fact]
    public async Task PostAsync_returns_api_failure_without_throwing()
    {
        var handler = new StubHandler("{\"success\":false,\"message\":[\"Unknown contact\"]}");
        var client = ManagoClient.Create(ValidOptions(), handler).Value!;

        var result = await client.Contacts.HasContactAsync(new HasContactRequest { Owner = "owner@example.test", Email = "contact@example.test" });

        Assert.False(result.IsSuccess);
        Assert.Equal(ManagoErrorKind.Api, result.Error!.Kind);
        Assert.Contains("Unknown contact", result.Error.Message);
    }

    [Fact]
    public void Create_returns_validation_result_for_missing_credentials()
    {
        var result = ManagoClient.Create(new ManagoOptions());

        Assert.False(result.IsSuccess);
        Assert.Equal(ManagoErrorKind.Validation, result.Error!.Kind);
    }

    private static ManagoOptions ValidOptions() => new ManagoOptions
    {
        Server = "app",
        ClientId = "client-id",
        ApiKey = "api-key",
        ApiSecret = "api-secret"
    };

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly string _response;
        public StubHandler(string response) => _response = response;
        public Uri? RequestUri { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_response, Encoding.UTF8, "application/json")
            };
        }
    }
}
