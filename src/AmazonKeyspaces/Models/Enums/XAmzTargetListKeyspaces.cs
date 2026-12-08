using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListKeyspaces>))]
public sealed class XAmzTargetListKeyspaces : OpenStringEnum<XAmzTargetListKeyspaces>
{
    private XAmzTargetListKeyspaces(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListKeyspaces KeyspacesServiceListKeyspaces = new(
        "KeyspacesService.ListKeyspaces");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceListKeyspaces, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceListKeyspaces => onKeyspacesServiceListKeyspaces(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceListKeyspaces, Action<string> otherwise)
    {
        if (this == KeyspacesServiceListKeyspaces) onKeyspacesServiceListKeyspaces();
        else otherwise(Value);
    }
}
