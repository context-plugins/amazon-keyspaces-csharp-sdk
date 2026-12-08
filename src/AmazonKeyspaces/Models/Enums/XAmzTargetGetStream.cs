using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetStream>))]
public sealed class XAmzTargetGetStream : OpenStringEnum<XAmzTargetGetStream>
{
    private XAmzTargetGetStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetStream KeyspacesStreamsGetStream = new("KeyspacesStreams.GetStream");

    public TResult Match<TResult>(Func<TResult> onKeyspacesStreamsGetStream, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesStreamsGetStream => onKeyspacesStreamsGetStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesStreamsGetStream, Action<string> otherwise)
    {
        if (this == KeyspacesStreamsGetStream) onKeyspacesStreamsGetStream();
        else otherwise(Value);
    }
}
