using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record ListTypesRequest
{
    /// <summary>
    /// The pagination token. To resume pagination, provide the NextToken value as an argument of a subsequent API invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The total number of types to return in the output. If the total number of types available is more than the value specified, a NextToken is provided in the output. To resume pagination, provide the NextToken value as an argument of a subsequent API invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The name of the keyspace that contains the listed types.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
