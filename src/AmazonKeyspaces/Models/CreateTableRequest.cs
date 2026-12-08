using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record CreateTableRequest
{
    /// <summary>
    /// The name of the keyspace that the table is going to be created in.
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

    [JsonPropertyName("schemaDefinition")]
    public required SchemaDefinition SchemaDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public Comment? Comment { get; init; }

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

    /// <summary>
    /// A list of key-value pair tags to be attached to the resource. For more information, see Adding tags and labels to Amazon Keyspaces resources in the Amazon Keyspaces Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSideTimestamps")]
    public ClientSideTimestamps? ClientSideTimestamps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingSpecification")]
    public AutoScalingSpecification? AutoScalingSpecification { get; init; }

    /// <summary>
    /// The optional Amazon Web Services Region specific settings of a multi-Region table. These settings overwrite the general settings of the table for the specified Region. For a multi-Region table in provisioned capacity mode, you can configure the table's read capacity differently for each Region's replica. The write capacity, however, remains synchronized between all replicas to ensure that there's enough capacity to replicate writes across all Regions. To define the read capacity for a table replica in a specific Region, you can do so by configuring the following parameters. region: The Region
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

    public virtual bool Equals(CreateTableRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && TableName.ValueEquals(other.TableName)
            && SchemaDefinition.ValueEquals(other.SchemaDefinition)
            && Comment.ValueEquals(other.Comment)
            && CapacitySpecification.ValueEquals(other.CapacitySpecification)
            && EncryptionSpecification.ValueEquals(other.EncryptionSpecification)
            && PointInTimeRecovery.ValueEquals(other.PointInTimeRecovery)
            && Ttl.ValueEquals(other.Ttl)
            && DefaultTimeToLive.ValueEquals(other.DefaultTimeToLive)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(SchemaDefinition);
        hash.AddValue(Comment);
        hash.AddValue(CapacitySpecification);
        hash.AddValue(EncryptionSpecification);
        hash.AddValue(PointInTimeRecovery);
        hash.AddValue(Ttl);
        hash.AddValue(DefaultTimeToLive);
        hash.AddValue(Tags);
        hash.AddValue(ClientSideTimestamps);
        hash.AddValue(AutoScalingSpecification);
        hash.AddValue(ReplicaSpecifications);
        hash.AddValue(CdcSpecification);
        hash.AddValue(WarmThroughputSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
