using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteKeyspace>))]
public sealed class XAmzTargetDeleteKeyspace : OpenStringEnum<XAmzTargetDeleteKeyspace>
{
    private XAmzTargetDeleteKeyspace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteKeyspace KeyspacesServiceDeleteKeyspace = new(
        "KeyspacesService.DeleteKeyspace");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceDeleteKeyspace, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceDeleteKeyspace => onKeyspacesServiceDeleteKeyspace(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceDeleteKeyspace, Action<string> otherwise)
    {
        if (this == KeyspacesServiceDeleteKeyspace) onKeyspacesServiceDeleteKeyspace();
        else otherwise(Value);
    }
}
