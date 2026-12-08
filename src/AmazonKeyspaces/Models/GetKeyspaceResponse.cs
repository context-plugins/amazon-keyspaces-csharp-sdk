using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record GetKeyspaceResponse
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
    /// Returns the ARN of the keyspace.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Returns the replication strategy of the keyspace. The options are SINGLE_REGION or MULTI_REGION.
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

    /// <summary>
    /// A list of all Regions the keyspace is replicated in after the update keyspace operation and their status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationGroupStatuses")]
    public IReadOnlyList<ReplicationGroupStatus>? ReplicationGroupStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetKeyspaceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && ReplicationStrategy.ValueEquals(other.ReplicationStrategy)
            && ReplicationRegions.ValueEquals(other.ReplicationRegions)
            && ReplicationGroupStatuses.ValueEquals(other.ReplicationGroupStatuses)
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
        hash.AddValue(ReplicationGroupStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
