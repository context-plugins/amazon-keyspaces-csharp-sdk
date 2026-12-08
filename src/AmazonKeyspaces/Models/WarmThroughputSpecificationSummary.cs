using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record WarmThroughputSpecificationSummary
{
    /// <summary>
    /// The number of read capacity units per second currently configured for warm throughput.
    /// </summary>
    [JsonPropertyName("readUnitsPerSecond")]
    public required int ReadUnitsPerSecond { get; init; }

    /// <summary>
    /// The number of write capacity units per second currently configured for warm throughput.
    /// </summary>
    [JsonPropertyName("writeUnitsPerSecond")]
    public required int WriteUnitsPerSecond { get; init; }

    /// <summary>
    /// The current status of the warm throughput configuration. Valid values are AVAILABLE when the configuration is active, and UPDATING when changes are being applied.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
