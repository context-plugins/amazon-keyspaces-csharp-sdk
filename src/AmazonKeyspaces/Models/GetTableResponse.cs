using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record GetTableResponse
{
    /// <summary>
    /// The name of the keyspace that the specified table is stored in.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the specified table.
    /// </summary>
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the specified table.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The creation timestamp of the specified table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTimestamp")]
    public DateTimeOffset? CreationTimestamp { get; init; }

    /// <summary>
    /// The current status of the specified table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaDefinition")]
    public SchemaDefinition? SchemaDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacitySpecification")]
    public CapacitySpecificationSummary? CapacitySpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionSpecification")]
    public EncryptionSpecification? EncryptionSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pointInTimeRecovery")]
    public PointInTimeRecoverySummary? PointInTimeRecovery { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ttl")]
    public TimeToLive? Ttl { get; init; }

    /// <summary>
    /// The default Time to Live settings in seconds of the specified table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultTimeToLive")]
    public int? DefaultTimeToLive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public Comment? Comment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSideTimestamps")]
    public ClientSideTimestamps? ClientSideTimestamps { get; init; }

    /// <summary>
    /// Returns the Amazon Web Services Region specific settings of all Regions a multi-Region table is replicated in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicaSpecifications")]
    public IReadOnlyList<ReplicaSpecificationSummary>? ReplicaSpecifications { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestStreamArn")]
    public string? LatestStreamArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdcSpecification")]
    public CdcSpecificationSummary? CdcSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warmThroughputSpecification")]
    public WarmThroughputSpecificationSummary? WarmThroughputSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTableResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && TableName.ValueEquals(other.TableName)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && Status.ValueEquals(other.Status)
            && SchemaDefinition.ValueEquals(other.SchemaDefinition)
            && CapacitySpecification.ValueEquals(other.CapacitySpecification)
            && EncryptionSpecification.ValueEquals(other.EncryptionSpecification)
            && PointInTimeRecovery.ValueEquals(other.PointInTimeRecovery)
            && Ttl.ValueEquals(other.Ttl)
            && DefaultTimeToLive.ValueEquals(other.DefaultTimeToLive)
            && Comment.ValueEquals(other.Comment)
            && ClientSideTimestamps.ValueEquals(other.ClientSideTimestamps)
            && ReplicaSpecifications.ValueEquals(other.ReplicaSpecifications)
            && LatestStreamArn.ValueEquals(other.LatestStreamArn)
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
        hash.AddValue(ResourceArn);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(Status);
        hash.AddValue(SchemaDefinition);
        hash.AddValue(CapacitySpecification);
        hash.AddValue(EncryptionSpecification);
        hash.AddValue(PointInTimeRecovery);
        hash.AddValue(Ttl);
        hash.AddValue(DefaultTimeToLive);
        hash.AddValue(Comment);
        hash.AddValue(ClientSideTimestamps);
        hash.AddValue(ReplicaSpecifications);
        hash.AddValue(LatestStreamArn);
        hash.AddValue(CdcSpecification);
        hash.AddValue(WarmThroughputSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
