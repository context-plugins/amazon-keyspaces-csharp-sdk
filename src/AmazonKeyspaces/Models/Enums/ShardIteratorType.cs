using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

/// <summary>
/// Determines how the shard iterator is positioned. Must be one of the following: TRIM_HORIZON - Start reading at the last untrimmed record in the shard, which is the oldest data record in the shard. AT_SEQUENCE_NUMBER - Start reading exactly from the specified sequence number. AFTER_SEQUENCE_NUMBER - Start reading right after the specified sequence number. LATEST - Start reading just after the most recent record in the shard, so that you always read the most recent data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShardIteratorType>))]
public sealed class ShardIteratorType : OpenStringEnum<ShardIteratorType>
{
    private ShardIteratorType(string value) : base(value)
    {
    }

    public static readonly ShardIteratorType TrimHorizon = new("TRIM_HORIZON");

    public static readonly ShardIteratorType Latest = new("LATEST");

    public static readonly ShardIteratorType AtSequenceNumber = new("AT_SEQUENCE_NUMBER");

    public static readonly ShardIteratorType AfterSequenceNumber = new("AFTER_SEQUENCE_NUMBER");

    public TResult Match<TResult>(Func<TResult> onTrimHorizon,
        Func<TResult> onLatest,
        Func<TResult> onAtSequenceNumber,
        Func<TResult> onAfterSequenceNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TrimHorizon => onTrimHorizon(),
            _ when this == Latest => onLatest(),
            _ when this == AtSequenceNumber => onAtSequenceNumber(),
            _ when this == AfterSequenceNumber => onAfterSequenceNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrimHorizon,
        Action onLatest,
        Action onAtSequenceNumber,
        Action onAfterSequenceNumber,
        Action<string> otherwise)
    {
        if (this == TrimHorizon) onTrimHorizon();
        else if (this == Latest) onLatest();
        else if (this == AtSequenceNumber) onAtSequenceNumber();
        else if (this == AfterSequenceNumber) onAfterSequenceNumber();
        else otherwise(Value);
    }
}
