using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateKeyspace>))]
public sealed class XAmzTargetUpdateKeyspace : OpenStringEnum<XAmzTargetUpdateKeyspace>
{
    private XAmzTargetUpdateKeyspace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateKeyspace KeyspacesServiceUpdateKeyspace = new(
        "KeyspacesService.UpdateKeyspace");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceUpdateKeyspace, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceUpdateKeyspace => onKeyspacesServiceUpdateKeyspace(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceUpdateKeyspace, Action<string> otherwise)
    {
        if (this == KeyspacesServiceUpdateKeyspace) onKeyspacesServiceUpdateKeyspace();
        else otherwise(Value);
    }
}
