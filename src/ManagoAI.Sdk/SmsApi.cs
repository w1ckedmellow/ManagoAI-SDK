using System.Threading;
using System.Threading.Tasks;
using ManagoAI.Sdk.Models;

namespace ManagoAI.Sdk;

public sealed class SmsApi
{
    private readonly ManagoClient _client;
    internal SmsApi(ManagoClient client) => _client = client;

    public Task<Result<SendSmsResponse>> SendAsync(SendSmsRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<SendSmsResponse>(ManagoEndpoints.Messaging.Send, request, cancellationToken);

    public Task<Result<SendSmsResponse>> SendTransactionalAsync(SendTransactionalSmsRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<SendSmsResponse>(ManagoEndpoints.Messaging.SendTransactional, request, cancellationToken);
}
