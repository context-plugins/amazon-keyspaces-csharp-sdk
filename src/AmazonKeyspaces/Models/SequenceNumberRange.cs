using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record SequenceNumberRange
{
    /// <summary>
    /// The starting sequence number of the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startingSequenceNumber")]
    public string? StartingSequenceNumber { get; init; }

    /// <summary>
    /// The ending sequence number of the range, which may be null for open-ended ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endingSequenceNumber")]
    public string? EndingSequenceNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
