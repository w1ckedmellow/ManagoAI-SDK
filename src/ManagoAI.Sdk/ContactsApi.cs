using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ManagoAI.Sdk.Models;

namespace ManagoAI.Sdk;

public sealed class ContactsApi
{
    private readonly ManagoClient _client;
    internal ContactsApi(ManagoClient client) => _client = client;

    public Task<Result<UpsertContactResponse>> UpsertAsync(UpsertContactRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<UpsertContactResponse>(ManagoEndpoints.Contacts.Upsert, request, cancellationToken);

    public Task<Result<ApiResponse>> DeleteAsync(DeleteContactRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<ApiResponse>(ManagoEndpoints.Contacts.Delete, request, cancellationToken);

    public Task<Result<ApiResponse>> BatchDeleteAsync(BatchContactRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<ApiResponse>(ManagoEndpoints.Contacts.BatchDelete, request, cancellationToken);

    public Task<Result<HasContactResponse>> HasContactAsync(HasContactRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<HasContactResponse>(ManagoEndpoints.Contacts.HasContact, request, cancellationToken);

    public Task<Result<ApiResponse>> AddFileAsync(object request, Stream file, string fileName, CancellationToken cancellationToken = default)
        => _client.PostFileAsync<ApiResponse>(ManagoEndpoints.Contacts.AddFile, request, file, fileName, cancellationToken);
}
