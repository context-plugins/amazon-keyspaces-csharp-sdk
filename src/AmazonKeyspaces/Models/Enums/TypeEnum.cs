using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

/// <summary>
/// The type of shard filter to use, which determines how the shardId parameter is interpreted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum ChildShards = new("CHILD_SHARDS");

    public TResult Match<TResult>(Func<TResult> onChildShards, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChildShards => onChildShards(),
            _ => otherwise(Value)
        };

    public void Match(Action onChildShards, Action<string> otherwise)
    {
        if (this == ChildShards) onChildShards();
        else otherwise(Value);
    }
}
