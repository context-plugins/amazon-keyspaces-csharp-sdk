using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record SchemaDefinition
{
    /// <summary>
    /// The regular columns of the table.
    /// </summary>
    [JsonPropertyName("allColumns")]
    public required IReadOnlyList<ColumnDefinition> AllColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The columns that are part of the partition key of the table .
    /// </summary>
    [JsonPropertyName("partitionKeys")]
    public required IReadOnlyList<PartitionKey> PartitionKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The columns that are part of the clustering key of the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusteringKeys")]
    public IReadOnlyList<ClusteringKey>? ClusteringKeys { get; init; }

    /// <summary>
    /// The columns that have been defined as STATIC. Static columns store values that are shared by all rows in the same partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("staticColumns")]
    public IReadOnlyList<StaticColumn>? StaticColumns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchemaDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllColumns.ValueEquals(other.AllColumns)
            && PartitionKeys.ValueEquals(other.PartitionKeys)
            && ClusteringKeys.ValueEquals(other.ClusteringKeys)
            && StaticColumns.ValueEquals(other.StaticColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllColumns);
        hash.AddValue(PartitionKeys);
        hash.AddValue(ClusteringKeys);
        hash.AddValue(StaticColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
