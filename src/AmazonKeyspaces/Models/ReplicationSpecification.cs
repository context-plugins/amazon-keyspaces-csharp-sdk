using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record ReplicationSpecification
{
    /// <summary>
    /// The replicationStrategy of a keyspace, the required value is SINGLE_REGION or MULTI_REGION.
    /// </summary>
    [JsonPropertyName("replicationStrategy")]
    public required string ReplicationStrategy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The regionList contains the Amazon Web Services Regions where the keyspace is replicated in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regionList")]
    public IReadOnlyList<string>? RegionList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationStrategy.ValueEquals(other.ReplicationStrategy)
            && RegionList.ValueEquals(other.RegionList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationStrategy);
        hash.AddValue(RegionList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
