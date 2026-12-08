using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetShardIterator>))]
public sealed class XAmzTargetGetShardIterator : OpenStringEnum<XAmzTargetGetShardIterator>
{
    private XAmzTargetGetShardIterator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetShardIterator KeyspacesStreamsGetShardIterator = new(
        "KeyspacesStreams.GetShardIterator");

    public TResult Match<TResult>(Func<TResult> onKeyspacesStreamsGetShardIterator, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesStreamsGetShardIterator => onKeyspacesStreamsGetShardIterator(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesStreamsGetShardIterator, Action<string> otherwise)
    {
        if (this == KeyspacesStreamsGetShardIterator) onKeyspacesStreamsGetShardIterator();
        else otherwise(Value);
    }
}
