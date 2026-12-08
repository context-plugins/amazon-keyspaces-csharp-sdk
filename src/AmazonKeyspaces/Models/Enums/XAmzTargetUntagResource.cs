using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource KeyspacesServiceUntagResource = new(
        "KeyspacesService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceUntagResource => onKeyspacesServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceUntagResource, Action<string> otherwise)
    {
        if (this == KeyspacesServiceUntagResource) onKeyspacesServiceUntagResource();
        else otherwise(Value);
    }
}
