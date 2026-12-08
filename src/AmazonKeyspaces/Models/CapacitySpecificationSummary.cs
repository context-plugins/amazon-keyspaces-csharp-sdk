using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record CapacitySpecificationSummary
{
    /// <summary>
    /// The read/write throughput capacity mode for a table. The options are: throughputMode:PAY_PER_REQUEST and throughputMode:PROVISIONED - Provisioned capacity mode requires readCapacityUnits and writeCapacityUnits as input. The default is throughput_mode:PAY_PER_REQUEST. For more information, see Read/write capacity modes in the Amazon Keyspaces Developer Guide.
    /// </summary>
    [JsonPropertyName("throughputMode")]
    public required string ThroughputMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The throughput capacity specified for read operations defined in read capacity units (RCUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readCapacityUnits")]
    public int? ReadCapacityUnits { get; init; }

    /// <summary>
    /// The throughput capacity specified for write operations defined in write capacity units (WCUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("writeCapacityUnits")]
    public int? WriteCapacityUnits { get; init; }

    /// <summary>
    /// The timestamp of the last operation that changed the provisioned throughput capacity of a table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateToPayPerRequestTimestamp")]
    public DateTimeOffset? LastUpdateToPayPerRequestTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
