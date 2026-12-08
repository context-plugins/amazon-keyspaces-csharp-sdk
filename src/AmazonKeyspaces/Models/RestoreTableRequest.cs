using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record RestoreTableRequest
{
    /// <summary>
    /// The keyspace name of the source table.
    /// </summary>
    [JsonPropertyName("sourceKeyspaceName")]
    public required string SourceKeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the source table.
    /// </summary>
    [JsonPropertyName("sourceTableName")]
    public required string SourceTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the target keyspace.
    /// </summary>
    [JsonPropertyName("targetKeyspaceName")]
    public required string TargetKeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the target table.
    /// </summary>
    [JsonPropertyName("targetTableName")]
    public required string TargetTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The restore timestamp in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("restoreTimestamp")]
    public DateTimeOffset? RestoreTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacitySpecificationOverride")]
    public CapacitySpecification? CapacitySpecificationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionSpecificationOverride")]
    public EncryptionSpecification? EncryptionSpecificationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pointInTimeRecoveryOverride")]
    public PointInTimeRecovery? PointInTimeRecoveryOverride { get; init; }

    /// <summary>
    /// A list of key-value pair tags to be attached to the restored table. For more information, see Adding tags and labels to Amazon Keyspaces resources in the Amazon Keyspaces Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagsOverride")]
    public IReadOnlyList<Tag>? TagsOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingSpecification")]
    public AutoScalingSpecification? AutoScalingSpecification { get; init; }

    /// <summary>
    /// The optional Region specific settings of a multi-Regional table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicaSpecifications")]
    public IReadOnlyList<ReplicaSpecification>? ReplicaSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RestoreTableRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceKeyspaceName.ValueEquals(other.SourceKeyspaceName)
            && SourceTableName.ValueEquals(other.SourceTableName)
            && TargetKeyspaceName.ValueEquals(other.TargetKeyspaceName)
            && TargetTableName.ValueEquals(other.TargetTableName)
            && RestoreTimestamp.ValueEquals(other.RestoreTimestamp)
            && CapacitySpecificationOverride.ValueEquals(other.CapacitySpecificationOverride)
            && EncryptionSpecificationOverride.ValueEquals(other.EncryptionSpecificationOverride)
            && PointInTimeRecoveryOverride.ValueEquals(other.PointInTimeRecoveryOverride)
            && TagsOverride.ValueEquals(other.TagsOverride)
            && AutoScalingSpecification.ValueEquals(other.AutoScalingSpecification)
            && ReplicaSpecifications.ValueEquals(other.ReplicaSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceKeyspaceName);
        hash.AddValue(SourceTableName);
        hash.AddValue(TargetKeyspaceName);
        hash.AddValue(TargetTableName);
        hash.AddValue(RestoreTimestamp);
        hash.AddValue(CapacitySpecificationOverride);
        hash.AddValue(EncryptionSpecificationOverride);
        hash.AddValue(PointInTimeRecoveryOverride);
        hash.AddValue(TagsOverride);
        hash.AddValue(AutoScalingSpecification);
        hash.AddValue(ReplicaSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
