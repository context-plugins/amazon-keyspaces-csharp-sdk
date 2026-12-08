using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;
using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Models;

public record Record
{
    /// <summary>
    /// The version of the record format, used to track the evolution of the record structure over time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventVersion")]
    public string? EventVersion { get; init; }

    /// <summary>
    /// The timestamp indicating when this change data capture record was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The origin or source of this change data capture record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("origin")]
    public Origin? Origin { get; init; }

    /// <summary>
    /// The partition key columns and their values for the affected row.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partitionKeys")]
    public IReadOnlyDictionary<string, KeyspacesCellValue>? PartitionKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The clustering key columns and their values for the affected row, which determine the order of rows within a partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusteringKeys")]
    public IReadOnlyDictionary<string, KeyspacesCellValue>? ClusteringKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newImage")]
    public KeyspacesRow? NewImage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oldImage")]
    public KeyspacesRow? OldImage { get; init; }

    /// <summary>
    /// A unique identifier assigned to this record within the shard, used for ordering and tracking purposes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sequenceNumber")]
    public string? SequenceNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Record? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventVersion.ValueEquals(other.EventVersion)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Origin.ValueEquals(other.Origin)
            && PartitionKeys.ValueEquals(other.PartitionKeys)
            && ClusteringKeys.ValueEquals(other.ClusteringKeys)
            && NewImage.ValueEquals(other.NewImage)
            && OldImage.ValueEquals(other.OldImage)
            && SequenceNumber.ValueEquals(other.SequenceNumber)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventVersion);
        hash.AddValue(CreatedAt);
        hash.AddValue(Origin);
        hash.AddValue(PartitionKeys);
        hash.AddValue(ClusteringKeys);
        hash.AddValue(NewImage);
        hash.AddValue(OldImage);
        hash.AddValue(SequenceNumber);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
