using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;
using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Models;

public record ShardFilter
{
    /// <summary>
    /// The type of shard filter to use, which determines how the shardId parameter is interpreted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// The identifier of a specific shard used to filter results based on the specified filter type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardId")]
    public string? ShardId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
