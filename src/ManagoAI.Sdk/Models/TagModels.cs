using System.Collections.Generic;

namespace ManagoAI.Sdk.Models;

public sealed class ListTagsRequest
{
    public string Owner { get; set; } = string.Empty;
    public bool ShowSystemTags { get; set; }
}

public sealed class ListTagsResponse : ApiResponse
{
    public List<TagSummary>? Tags { get; set; }
}

public sealed class TagSummary
{
    public string Tag { get; set; } = string.Empty;
    public int NumberOfTagged { get; set; }
}
