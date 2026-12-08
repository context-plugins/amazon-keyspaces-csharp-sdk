using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource KeyspacesServiceListTagsForResource = new(
        "KeyspacesService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceListTagsForResource => onKeyspacesServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceListTagsForResource, Action<string> otherwise)
    {
        if (this == KeyspacesServiceListTagsForResource) onKeyspacesServiceListTagsForResource();
        else otherwise(Value);
    }
}
