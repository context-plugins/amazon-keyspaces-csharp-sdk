using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record WarmThroughputSpecification
{
    /// <summary>
    /// The number of read capacity units per second to pre-warm the table for read capacity throughput. The minimum value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readUnitsPerSecond")]
    public int? ReadUnitsPerSecond { get; init; }

    /// <summary>
    /// The number of write capacity units per second to pre-warm the table for write capacity throughput. The minimum value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("writeUnitsPerSecond")]
    public int? WriteUnitsPerSecond { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
