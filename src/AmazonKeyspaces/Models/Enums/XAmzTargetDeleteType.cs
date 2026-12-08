using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteType>))]
public sealed class XAmzTargetDeleteType : OpenStringEnum<XAmzTargetDeleteType>
{
    private XAmzTargetDeleteType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteType KeyspacesServiceDeleteType = new("KeyspacesService.DeleteType");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceDeleteType, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceDeleteType => onKeyspacesServiceDeleteType(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceDeleteType, Action<string> otherwise)
    {
        if (this == KeyspacesServiceDeleteType) onKeyspacesServiceDeleteType();
        else otherwise(Value);
    }
}
