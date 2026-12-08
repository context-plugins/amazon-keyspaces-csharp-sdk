using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTypes>))]
public sealed class XAmzTargetListTypes : OpenStringEnum<XAmzTargetListTypes>
{
    private XAmzTargetListTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTypes KeyspacesServiceListTypes = new("KeyspacesService.ListTypes");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceListTypes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceListTypes => onKeyspacesServiceListTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceListTypes, Action<string> otherwise)
    {
        if (this == KeyspacesServiceListTypes) onKeyspacesServiceListTypes();
        else otherwise(Value);
    }
}
