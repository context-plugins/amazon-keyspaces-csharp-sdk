using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRecords>))]
public sealed class XAmzTargetGetRecords : OpenStringEnum<XAmzTargetGetRecords>
{
    private XAmzTargetGetRecords(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRecords KeyspacesStreamsGetRecords = new("KeyspacesStreams.GetRecords");

    public TResult Match<TResult>(Func<TResult> onKeyspacesStreamsGetRecords, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesStreamsGetRecords => onKeyspacesStreamsGetRecords(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesStreamsGetRecords, Action<string> otherwise)
    {
        if (this == KeyspacesStreamsGetRecords) onKeyspacesStreamsGetRecords();
        else otherwise(Value);
    }
}
