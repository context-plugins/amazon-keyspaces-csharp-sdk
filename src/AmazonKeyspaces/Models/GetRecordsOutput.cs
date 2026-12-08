using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record GetRecordsOutput
{
    /// <summary>
    /// An array of change data records retrieved from the specified shard. Each record represents a single data modification (insert, update, or delete) to a row in the Amazon Keyspaces table. Records include the primary key columns and information about what data was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changeRecords")]
    public IReadOnlyList<Record>? ChangeRecords { get; init; }

    /// <summary>
    /// The next position in the shard from which to start sequentially reading data records. If null, the shard has been closed and the requested iterator will not return any more data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextShardIterator")]
    public string? NextShardIterator { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iteratorDescription")]
    public IteratorDescription? IteratorDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRecordsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChangeRecords.ValueEquals(other.ChangeRecords)
            && NextShardIterator.ValueEquals(other.NextShardIterator)
            && IteratorDescription.ValueEquals(other.IteratorDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChangeRecords);
        hash.AddValue(NextShardIterator);
        hash.AddValue(IteratorDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
