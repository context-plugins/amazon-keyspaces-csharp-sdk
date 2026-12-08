using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;
using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Models;

public record GetStreamOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the stream within Amazon Keyspaces. This ARN can be used in other API operations to reference this specific stream.
    /// </summary>
    [JsonPropertyName("streamArn")]
    public required string StreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A timestamp that serves as a unique identifier for this stream, used for debugging and monitoring purposes. The stream label represents the point in time when the stream was created.
    /// </summary>
    [JsonPropertyName("streamLabel")]
    public required string StreamLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the stream. Values can be ENABLING, ENABLED, DISABLING, or DISABLED. Operations on the stream depend on its current status.
    /// </summary>
    [JsonPropertyName("streamStatus")]
    public required StreamStatus StreamStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the data records in this stream. Currently, this can be one of the following options: NEW_AND_OLD_IMAGES - both versions of the row, before and after the change. This is the default. NEW_IMAGE - the version of the row after the change. OLD_IMAGE - the version of the row before the change. KEYS_ONLY - the partition and clustering keys of the row that was changed.
    /// </summary>
    [JsonPropertyName("streamViewType")]
    public required StreamViewType StreamViewType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the request to create this stream was issued. The value is represented in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("creationRequestDateTime")]
    public required DateTimeOffset CreationRequestDateTime { get; init; }

    /// <summary>
    /// The name of the keyspace containing the table associated with this stream. The keyspace name is part of the table's hierarchical identifier in Amazon Keyspaces.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the table associated with this stream. The stream captures changes to rows in this Amazon Keyspaces table.
    /// </summary>
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of shard objects associated with this stream. Each shard contains a subset of the stream's data records and has its own unique identifier. The collection of shards represents the complete stream data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shards")]
    public IReadOnlyList<Shard>? Shards { get; init; }

    /// <summary>
    /// A pagination token that can be used in a subsequent GetStream request. This token is returned if the response contains more shards than can be returned in a single response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetStreamOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StreamArn.ValueEquals(other.StreamArn)
            && StreamLabel.ValueEquals(other.StreamLabel)
            && StreamStatus.ValueEquals(other.StreamStatus)
            && StreamViewType.ValueEquals(other.StreamViewType)
            && CreationRequestDateTime.ValueEquals(other.CreationRequestDateTime)
            && KeyspaceName.ValueEquals(other.KeyspaceName)
            && TableName.ValueEquals(other.TableName)
            && Shards.ValueEquals(other.Shards)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StreamArn);
        hash.AddValue(StreamLabel);
        hash.AddValue(StreamStatus);
        hash.AddValue(StreamViewType);
        hash.AddValue(CreationRequestDateTime);
        hash.AddValue(KeyspaceName);
        hash.AddValue(TableName);
        hash.AddValue(Shards);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
