using System.Threading;
using System.Threading.Tasks;
using ManagoAI.Sdk.Models;

namespace ManagoAI.Sdk;

public sealed class EmailApi
{
    private readonly ManagoClient _client;
    internal EmailApi(ManagoClient client) => _client = client;

    public Task<Result<SendEmailResponse>> SendAsync(SendEmailRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<SendEmailResponse>(ManagoEndpoints.Email.Send, request, cancellationToken);

    public Task<Result<SendEmailResponse>> SendTransactionalAsync(SendTransactionalEmailRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<SendEmailResponse>(ManagoEndpoints.Email.SendTransactional, request, cancellationToken);

    public Task<Result<UpsertEmailResponse>> UpsertAsync(UpsertEmailRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<UpsertEmailResponse>(ManagoEndpoints.Email.Upsert, request, cancellationToken);

    public Task<Result<SendConfirmationResponse>> SendConfirmationAsync(SendConfirmationRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<SendConfirmationResponse>(ManagoEndpoints.Email.SendConfirmation, request, cancellationToken);
}
