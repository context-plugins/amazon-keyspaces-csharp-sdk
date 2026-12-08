using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListStreams>))]
public sealed class XAmzTargetListStreams : OpenStringEnum<XAmzTargetListStreams>
{
    private XAmzTargetListStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListStreams KeyspacesStreamsListStreams = new("KeyspacesStreams.ListStreams");

    public TResult Match<TResult>(Func<TResult> onKeyspacesStreamsListStreams, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesStreamsListStreams => onKeyspacesStreamsListStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesStreamsListStreams, Action<string> otherwise)
    {
        if (this == KeyspacesStreamsListStreams) onKeyspacesStreamsListStreams();
        else otherwise(Value);
    }
}
