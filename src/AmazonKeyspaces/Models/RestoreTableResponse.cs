using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record RestoreTableResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the restored table.
    /// </summary>
    [JsonPropertyName("restoredTableARN")]
    public required string RestoredTableArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
