using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;
using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Models;

public record IteratorDescription
{
    /// <summary>
    /// Indicates the current iterator's position within the shard. The possible values are: AT_TIP - No more records are currently available. BEHIND_TIP - Additional records may be available. Stream progresses in absence of customer records. BEHIND_TIP with an empty changeRecords list indicates the stream is progressing but no customer records are available at this position. Continue polling normally.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iteratorPosition")]
    public IteratorPosition? IteratorPosition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
