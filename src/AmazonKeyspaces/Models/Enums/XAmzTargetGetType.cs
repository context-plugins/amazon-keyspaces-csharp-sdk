using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetType>))]
public sealed class XAmzTargetGetType : OpenStringEnum<XAmzTargetGetType>
{
    private XAmzTargetGetType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetType KeyspacesServiceGetType = new("KeyspacesService.GetType");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceGetType, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceGetType => onKeyspacesServiceGetType(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceGetType, Action<string> otherwise)
    {
        if (this == KeyspacesServiceGetType) onKeyspacesServiceGetType();
        else otherwise(Value);
    }
}
