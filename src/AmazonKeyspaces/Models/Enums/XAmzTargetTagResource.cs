using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource KeyspacesServiceTagResource = new("KeyspacesService.TagResource");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceTagResource => onKeyspacesServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceTagResource, Action<string> otherwise)
    {
        if (this == KeyspacesServiceTagResource) onKeyspacesServiceTagResource();
        else otherwise(Value);
    }
}
