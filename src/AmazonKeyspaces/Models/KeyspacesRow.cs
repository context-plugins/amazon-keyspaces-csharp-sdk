using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record KeyspacesRow
{
    /// <summary>
    /// A map of regular (non-static) column cells in the row, where keys are column names and values are the corresponding cells.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valueCells")]
    public IReadOnlyDictionary<string, KeyspacesCell>? ValueCells
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of static column cells shared by all rows with the same partition key, where keys are column names and values are the corresponding cells.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("staticCells")]
    public IReadOnlyDictionary<string, KeyspacesCell>? StaticCells
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rowMetadata")]
    public KeyspacesMetadata? RowMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KeyspacesRow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ValueCells.ValueEquals(other.ValueCells)
            && StaticCells.ValueEquals(other.StaticCells)
            && RowMetadata.ValueEquals(other.RowMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ValueCells);
        hash.AddValue(StaticCells);
        hash.AddValue(RowMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
