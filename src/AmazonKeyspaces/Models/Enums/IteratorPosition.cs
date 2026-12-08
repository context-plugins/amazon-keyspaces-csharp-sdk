using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

/// <summary>
/// Indicates the current iterator's position within the shard. The possible values are: AT_TIP - No more records are currently available. BEHIND_TIP - Additional records may be available. Stream progresses in absence of customer records. BEHIND_TIP with an empty changeRecords list indicates the stream is progressing but no customer records are available at this position. Continue polling normally.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IteratorPosition>))]
public sealed class IteratorPosition : OpenStringEnum<IteratorPosition>
{
    private IteratorPosition(string value) : base(value)
    {
    }

    public static readonly IteratorPosition AtTip = new("AT_TIP");

    public static readonly IteratorPosition BehindTip = new("BEHIND_TIP");

    public TResult Match<TResult>(Func<TResult> onAtTip, Func<TResult> onBehindTip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AtTip => onAtTip(),
            _ when this == BehindTip => onBehindTip(),
            _ => otherwise(Value)
        };

    public void Match(Action onAtTip, Action onBehindTip, Action<string> otherwise)
    {
        if (this == AtTip) onAtTip();
        else if (this == BehindTip) onBehindTip();
        else otherwise(Value);
    }
}
