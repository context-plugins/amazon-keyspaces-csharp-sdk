using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record GetTableAutoScalingSettingsResponse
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
    /// The name of the table.
    /// </summary>
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the table.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingSpecification")]
    public AutoScalingSpecification? AutoScalingSpecification { get; init; }

    /// <summary>
    /// The Amazon Web Services Region specific settings of a multi-Region table. Returns the settings for all Regions the table is replicated in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicaSpecifications")]
    public IReadOnlyList<ReplicaAutoScalingSpecification>? ReplicaSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTableAutoScalingSettingsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && TableName.ValueEquals(other.TableName)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && AutoScalingSpecification.ValueEquals(other.AutoScalingSpecification)
            && ReplicaSpecifications.ValueEquals(other.ReplicaSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyspaceName);
        hash.AddValue(TableName);
        hash.AddValue(ResourceArn);
        hash.AddValue(AutoScalingSpecification);
        hash.AddValue(ReplicaSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
