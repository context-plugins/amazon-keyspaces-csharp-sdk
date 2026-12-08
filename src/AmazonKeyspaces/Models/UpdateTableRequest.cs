using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record UpdateTableRequest
{
    /// <summary>
    /// The name of the keyspace the specified table is stored in.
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
    /// For each column to be added to the specified table: name - The name of the column. type - An Amazon Keyspaces data type. For more information, see Data types in the Amazon Keyspaces Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addColumns")]
    public IReadOnlyList<ColumnDefinition>? AddColumns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacitySpecification")]
    public CapacitySpecification? CapacitySpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionSpecification")]
    public EncryptionSpecification? EncryptionSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pointInTimeRecovery")]
    public PointInTimeRecovery? PointInTimeRecovery { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ttl")]
    public TimeToLive? Ttl { get; init; }

    /// <summary>
    /// The default Time to Live setting in seconds for the table. For more information, see Setting the default TTL value for a table in the Amazon Keyspaces Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultTimeToLive")]
    public int? DefaultTimeToLive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSideTimestamps")]
    public ClientSideTimestamps? ClientSideTimestamps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingSpecification")]
    public AutoScalingSpecification? AutoScalingSpecification { get; init; }

    /// <summary>
    /// The Region specific settings of a multi-Regional table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicaSpecifications")]
    public IReadOnlyList<ReplicaSpecification>? ReplicaSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdcSpecification")]
    public CdcSpecification? CdcSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warmThroughputSpecification")]
    public WarmThroughputSpecification? WarmThroughputSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTableRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && TableName.ValueEquals(other.TableName)
            && AddColumns.ValueEquals(other.AddColumns)
            && CapacitySpecification.ValueEquals(other.CapacitySpecification)
            && EncryptionSpecification.ValueEquals(other.EncryptionSpecification)
            && PointInTimeRecovery.ValueEquals(other.PointInTimeRecovery)
            && Ttl.ValueEquals(other.Ttl)
            && DefaultTimeToLive.ValueEquals(other.DefaultTimeToLive)
            && ClientSideTimestamps.ValueEquals(other.ClientSideTimestamps)
            && AutoScalingSpecification.ValueEquals(other.AutoScalingSpecification)
            && ReplicaSpecifications.ValueEquals(other.ReplicaSpecifications)
            && CdcSpecification.ValueEquals(other.CdcSpecification)
            && WarmThroughputSpecification.ValueEquals(other.WarmThroughputSpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyspaceName);
        hash.AddValue(TableName);
        hash.AddValue(AddColumns);
        hash.AddValue(CapacitySpecification);
        hash.AddValue(EncryptionSpecification);
        hash.AddValue(PointInTimeRecovery);
        hash.AddValue(Ttl);
        hash.AddValue(DefaultTimeToLive);
        hash.AddValue(ClientSideTimestamps);
        hash.AddValue(AutoScalingSpecification);
        hash.AddValue(ReplicaSpecifications);
        hash.AddValue(CdcSpecification);
        hash.AddValue(WarmThroughputSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
