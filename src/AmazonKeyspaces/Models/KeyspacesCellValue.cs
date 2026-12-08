using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record KeyspacesCellValue
{
    /// <summary>
    /// A value of ASCII text type, containing US-ASCII characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("asciiT")]
    public string? AsciiT { get; init; }

    /// <summary>
    /// A 64-bit signed integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bigintT")]
    public string? BigintT { get; init; }

    /// <summary>
    /// A binary large object (BLOB) value stored as a Base64-encoded string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blobT")]
    public string? BlobT { get; init; }

    /// <summary>
    /// A Boolean value, either true or false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("boolT")]
    public bool? BoolT { get; init; }

    /// <summary>
    /// A distributed counter value that can be incremented and decremented.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("counterT")]
    public string? CounterT { get; init; }

    /// <summary>
    /// A date value without a time component, represented as days since epoch (January 1, 1970).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateT")]
    public string? DateT { get; init; }

    /// <summary>
    /// A variable-precision decimal number value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decimalT")]
    public string? DecimalT { get; init; }

    /// <summary>
    /// A 64-bit double-precision floating point value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doubleT")]
    public string? DoubleT { get; init; }

    /// <summary>
    /// A duration value with nanosecond precision, representing a period of time encoded as 32-bit months, 32-bit days, and 64-bit nanoseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationT")]
    public string? DurationT { get; init; }

    /// <summary>
    /// A 32-bit single-precision floating point value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("floatT")]
    public string? FloatT { get; init; }

    /// <summary>
    /// An IP address value, either IPv4 or IPv6 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inetT")]
    public string? InetT { get; init; }

    /// <summary>
    /// A 32-bit signed integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intT")]
    public string? IntT { get; init; }

    /// <summary>
    /// An ordered collection of elements that can contain duplicate values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listT")]
    public IReadOnlyList<KeyspacesCell>? ListT { get; init; }

    /// <summary>
    /// A collection of key-value pairs where each key is unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapT")]
    public IReadOnlyList<KeyspacesCellMapDefinition>? MapT { get; init; }

    /// <summary>
    /// An unordered collection of unique elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("setT")]
    public IReadOnlyList<KeyspacesCell>? SetT { get; init; }

    /// <summary>
    /// A 16-bit signed integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("smallintT")]
    public string? SmallintT { get; init; }

    /// <summary>
    /// A UTF-8 encoded string value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textT")]
    public string? TextT { get; init; }

    /// <summary>
    /// A time value without a date component, with nanosecond precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeT")]
    public string? TimeT { get; init; }

    /// <summary>
    /// A timestamp value representing date and time with millisecond precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestampT")]
    public string? TimestampT { get; init; }

    /// <summary>
    /// A universally unique identifier (UUID) that includes a timestamp component, ensuring both uniqueness and time ordering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeuuidT")]
    public string? TimeuuidT { get; init; }

    /// <summary>
    /// An 8-bit signed integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tinyintT")]
    public string? TinyintT { get; init; }

    /// <summary>
    /// A fixed-length ordered list of elements, where each element can be of a different data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tupleT")]
    public IReadOnlyList<KeyspacesCell>? TupleT { get; init; }

    /// <summary>
    /// A universally unique identifier (UUID) value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuidT")]
    public string? UuidT { get; init; }

    /// <summary>
    /// A UTF-8 encoded string value, functionally equivalent to text type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("varcharT")]
    public string? VarcharT { get; init; }

    /// <summary>
    /// An integer value within the +/-10^38 range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("varintT")]
    public string? VarintT { get; init; }

    /// <summary>
    /// A user-defined type (UDT) value consisting of named fields, each with its own data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udtT")]
    public IReadOnlyDictionary<string, KeyspacesCell>? UdtT
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KeyspacesCellValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AsciiT.ValueEquals(other.AsciiT)
            && BigintT.ValueEquals(other.BigintT)
            && BlobT.ValueEquals(other.BlobT)
            && BoolT.ValueEquals(other.BoolT)
            && CounterT.ValueEquals(other.CounterT)
            && DateT.ValueEquals(other.DateT)
            && DecimalT.ValueEquals(other.DecimalT)
            && DoubleT.ValueEquals(other.DoubleT)
            && DurationT.ValueEquals(other.DurationT)
            && FloatT.ValueEquals(other.FloatT)
            && InetT.ValueEquals(other.InetT)
            && IntT.ValueEquals(other.IntT)
            && ListT.ValueEquals(other.ListT)
            && MapT.ValueEquals(other.MapT)
            && SetT.ValueEquals(other.SetT)
            && SmallintT.ValueEquals(other.SmallintT)
            && TextT.ValueEquals(other.TextT)
            && TimeT.ValueEquals(other.TimeT)
            && TimestampT.ValueEquals(other.TimestampT)
            && TimeuuidT.ValueEquals(other.TimeuuidT)
            && TinyintT.ValueEquals(other.TinyintT)
            && TupleT.ValueEquals(other.TupleT)
            && UuidT.ValueEquals(other.UuidT)
            && VarcharT.ValueEquals(other.VarcharT)
            && VarintT.ValueEquals(other.VarintT)
            && UdtT.ValueEquals(other.UdtT)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AsciiT);
        hash.AddValue(BigintT);
        hash.AddValue(BlobT);
        hash.AddValue(BoolT);
        hash.AddValue(CounterT);
        hash.AddValue(DateT);
        hash.AddValue(DecimalT);
        hash.AddValue(DoubleT);
        hash.AddValue(DurationT);
        hash.AddValue(FloatT);
        hash.AddValue(InetT);
        hash.AddValue(IntT);
        hash.AddValue(ListT);
        hash.AddValue(MapT);
        hash.AddValue(SetT);
        hash.AddValue(SmallintT);
        hash.AddValue(TextT);
        hash.AddValue(TimeT);
        hash.AddValue(TimestampT);
        hash.AddValue(TimeuuidT);
        hash.AddValue(TinyintT);
        hash.AddValue(TupleT);
        hash.AddValue(UuidT);
        hash.AddValue(VarcharT);
        hash.AddValue(VarintT);
        hash.AddValue(UdtT);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
