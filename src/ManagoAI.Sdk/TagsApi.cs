using System.Threading;
using System.Threading.Tasks;
using ManagoAI.Sdk.Models;

namespace ManagoAI.Sdk;

public sealed class TagsApi
{
    private readonly ManagoClient _client;
    internal TagsApi(ManagoClient client) => _client = client;

    public Task<Result<ListTagsResponse>> ListAsync(ListTagsRequest request, CancellationToken cancellationToken = default)
        => _client.PostJsonAsync<ListTagsResponse>(ManagoEndpoints.Contacts.Tags, request, cancellationToken);
}
