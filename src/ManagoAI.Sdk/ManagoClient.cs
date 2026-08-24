using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace ManagoAI.Sdk;

public sealed class ManagoClient : IDisposable
{
    private readonly ManagoOptions _options;
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private ManagoClient(ManagoOptions options, HttpClient httpClient)
    {
        _options = options;
        _httpClient = httpClient;
        Contacts = new ContactsApi(this);
        Tags = new TagsApi(this);
        Email = new EmailApi(this);
        Sms = new SmsApi(this);
    }

    public ContactsApi Contacts { get; }
    public TagsApi Tags { get; }
    public EmailApi Email { get; }
    public SmsApi Sms { get; }

    public static Result<ManagoClient> Create(ManagoOptions options, HttpMessageHandler? handler = null)
    {
        if (options == null)
            return Result<ManagoClient>.Failure(new ManagoError(ManagoErrorKind.Validation, "Options are required."));
        var baseUri = options.GetApiBaseUri();
        if (!baseUri.IsSuccess)
            return Result<ManagoClient>.Failure(baseUri.Error!);

        try
        {
            var client = handler == null ? new HttpClient() : new HttpClient(handler, false);
            client.BaseAddress = baseUri.Value;
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            return Result<ManagoClient>.Success(new ManagoClient(options, client));
        }
        catch (Exception ex)
        {
            return Result<ManagoClient>.Failure(new ManagoError(ManagoErrorKind.Transport, ex.Message));
        }
    }

    public static Result<ManagoClient> Create(ManagoOptions options, IWebProxy proxy)
    {
        if (proxy == null)
            return Result<ManagoClient>.Failure(new ManagoError(ManagoErrorKind.Validation, "Proxy is required."));
        return Create(options, new HttpClientHandler { Proxy = proxy, UseProxy = true });
    }

    public Task<Result<TResponse>> PostAsync<TResponse>(string endpoint, object? request = null, CancellationToken cancellationToken = default)
        => PostJsonAsync<TResponse>(endpoint, request, cancellationToken);

    internal async Task<Result<TResponse>> PostJsonAsync<TResponse>(string endpoint, object? request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Validation, "Endpoint is required."));

        var payload = BuildAuthenticatedJson(request);
        if (!payload.IsSuccess)
            return Result<TResponse>.Failure(payload.Error!);

        try
        {
            using (var content = new StringContent(payload.Value!, Encoding.UTF8, "application/json"))
            using (var response = await _httpClient.PostAsync(endpoint, content, cancellationToken).ConfigureAwait(false))
            {
                var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Http, "Manago returned HTTP " + (int)response.StatusCode + ".", (int)response.StatusCode, body));
                return DeserializeResponse<TResponse>(body);
            }
        }
        catch (OperationCanceledException)
        {
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Transport, "The request was canceled."));
        }
        catch (HttpRequestException ex)
        {
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Transport, ex.Message));
        }
        catch (Exception ex)
        {
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Transport, ex.Message));
        }
    }

    internal async Task<Result<TResponse>> PostFileAsync<TResponse>(string endpoint, object request, Stream file, string fileName, CancellationToken cancellationToken)
    {
        if (file == null || !file.CanRead || string.IsNullOrWhiteSpace(fileName))
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Validation, "A readable file stream and file name are required."));
        var payload = BuildAuthenticatedJson(request);
        if (!payload.IsSuccess)
            return Result<TResponse>.Failure(payload.Error!);

        try
        {
            using (var form = new MultipartFormDataContent())
            using (var requestContent = new StringContent(payload.Value!, Encoding.UTF8, "application/json"))
            using (var fileContent = new StreamContent(file))
            {
                form.Add(requestContent, "request");
                form.Add(fileContent, "file", fileName);
                using (var response = await _httpClient.PostAsync(endpoint, form, cancellationToken).ConfigureAwait(false))
                {
                    var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!response.IsSuccessStatusCode)
                        return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Http, "Manago returned HTTP " + (int)response.StatusCode + ".", (int)response.StatusCode, body));
                    return DeserializeResponse<TResponse>(body);
                }
            }
        }
        catch (OperationCanceledException)
        {
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Transport, "The request was canceled."));
        }
        catch (Exception ex)
        {
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Transport, ex.Message));
        }
    }

    private Result<string> BuildAuthenticatedJson(object? request)
    {
        try
        {
            var values = new Dictionary<string, object?>
            {
                ["clientId"] = _options.ClientId,
                ["apiKey"] = _options.ApiKey,
                ["requestTime"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                ["sha"] = ComputeSha()
            };
            if (request != null)
            {
                using (var document = JsonDocument.Parse(JsonSerializer.Serialize(request, _jsonOptions)))
                {
                    if (document.RootElement.ValueKind != JsonValueKind.Object)
                        return Result<string>.Failure(new ManagoError(ManagoErrorKind.Validation, "Requests must serialize to a JSON object."));
                    foreach (var property in document.RootElement.EnumerateObject())
                    {
                        if (property.Name == "clientId" || property.Name == "apiKey" || property.Name == "requestTime" || property.Name == "sha")
                            continue;
                        values[property.Name] = property.Value.Clone();
                    }
                }
            }
            return Result<string>.Success(JsonSerializer.Serialize(values, _jsonOptions));
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(new ManagoError(ManagoErrorKind.Serialization, ex.Message));
        }
    }

    private Result<TResponse> DeserializeResponse<TResponse>(string body)
    {
        try
        {
            using (var document = JsonDocument.Parse(body))
            {
                if (document.RootElement.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
                {
                    var message = document.RootElement.TryGetProperty("message", out var apiMessage) ? apiMessage.ToString() : "Manago rejected the request.";
                    return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Api, message, null, body));
                }
            }
            var result = JsonSerializer.Deserialize<TResponse>(body, _jsonOptions);
            return result == null
                ? Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Serialization, "Manago returned an empty response."))
                : Result<TResponse>.Success(result);
        }
        catch (JsonException ex)
        {
            return Result<TResponse>.Failure(new ManagoError(ManagoErrorKind.Serialization, ex.Message, null, body));
        }
    }

    private string ComputeSha()
    {
        using (var sha1 = SHA1.Create())
        {
            var bytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(_options.ApiKey + _options.ClientId + _options.ApiSecret));
            var builder = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
