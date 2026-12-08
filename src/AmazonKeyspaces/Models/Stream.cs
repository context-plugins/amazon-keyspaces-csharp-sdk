using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record Stream
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies this stream.
    /// </summary>
    [JsonPropertyName("streamArn")]
    public required string StreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the keyspace containing the table associated with this stream.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the table associated with this stream.
    /// </summary>
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for this stream that can be used in stream operations.
    /// </summary>
    [JsonPropertyName("streamLabel")]
    public required string StreamLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
