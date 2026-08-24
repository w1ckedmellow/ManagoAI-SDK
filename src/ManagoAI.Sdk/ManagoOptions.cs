using System;
using System.Text.RegularExpressions;

namespace ManagoAI.Sdk;

public sealed class ManagoOptions
{
    private static readonly Regex ServerName = new Regex("^[a-zA-Z0-9-]+$", RegexOptions.Compiled);

    public string Server { get; set; } = "app";
    public string ClientId { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;

    public Result<Uri> GetApiBaseUri()
    {
        if (string.IsNullOrWhiteSpace(ClientId) || string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(ApiSecret))
            return Result<Uri>.Failure(new ManagoError(ManagoErrorKind.Validation, "ClientId, ApiKey, and ApiSecret are required."));
        if (string.IsNullOrWhiteSpace(Server) || !ServerName.IsMatch(Server))
            return Result<Uri>.Failure(new ManagoError(ManagoErrorKind.Validation, "Server must be a Manago server name such as 'app', 'app2', or 'app3'."));

        return Result<Uri>.Success(new Uri("https://" + Server + ".manago.ai/api/", UriKind.Absolute));
    }
}
