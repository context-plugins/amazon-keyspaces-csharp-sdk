using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetKeyspace>))]
public sealed class XAmzTargetGetKeyspace : OpenStringEnum<XAmzTargetGetKeyspace>
{
    private XAmzTargetGetKeyspace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetKeyspace KeyspacesServiceGetKeyspace = new("KeyspacesService.GetKeyspace");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceGetKeyspace, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceGetKeyspace => onKeyspacesServiceGetKeyspace(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceGetKeyspace, Action<string> otherwise)
    {
        if (this == KeyspacesServiceGetKeyspace) onKeyspacesServiceGetKeyspace();
        else otherwise(Value);
    }
}
