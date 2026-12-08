using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record KeyspaceSummary
{
    /// <summary>
    /// The name of the keyspace.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the keyspace in the format of an Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This property specifies if a keyspace is a single Region keyspace or a multi-Region keyspace. The available values are SINGLE_REGION or MULTI_REGION.
    /// </summary>
    [JsonPropertyName("replicationStrategy")]
    public required string ReplicationStrategy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If the replicationStrategy of the keyspace is MULTI_REGION, a list of replication Regions is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationRegions")]
    public IReadOnlyList<string>? ReplicationRegions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KeyspaceSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && ReplicationStrategy.ValueEquals(other.ReplicationStrategy)
            && ReplicationRegions.ValueEquals(other.ReplicationRegions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyspaceName);
        hash.AddValue(ResourceArn);
        hash.AddValue(ReplicationStrategy);
        hash.AddValue(ReplicationRegions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
