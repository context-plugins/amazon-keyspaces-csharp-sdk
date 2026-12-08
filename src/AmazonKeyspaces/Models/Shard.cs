using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record Shard
{
    /// <summary>
    /// A unique identifier for this shard within the stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardId")]
    public string? ShardId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sequenceNumberRange")]
    public SequenceNumberRange? SequenceNumberRange { get; init; }

    /// <summary>
    /// The identifiers of parent shards that this shard evolved from, if this shard was created through resharding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentShardIds")]
    public IReadOnlyList<string>? ParentShardIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Shard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ShardId.ValueEquals(other.ShardId)
            && SequenceNumberRange.ValueEquals(other.SequenceNumberRange)
            && ParentShardIds.ValueEquals(other.ParentShardIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ShardId);
        hash.AddValue(SequenceNumberRange);
        hash.AddValue(ParentShardIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
