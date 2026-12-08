using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record DeleteTypeResponse
{
    /// <summary>
    /// The unique identifier of the keyspace from which the type was deleted in the format of an Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("keyspaceArn")]
    public required string KeyspaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the type that was deleted.
    /// </summary>
    [JsonPropertyName("typeName")]
    public required string TypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
