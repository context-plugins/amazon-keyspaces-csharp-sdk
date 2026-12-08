using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget KeyspacesServiceCreateKeyspace = new("KeyspacesService.CreateKeyspace");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceCreateKeyspace, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceCreateKeyspace => onKeyspacesServiceCreateKeyspace(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceCreateKeyspace, Action<string> otherwise)
    {
        if (this == KeyspacesServiceCreateKeyspace) onKeyspacesServiceCreateKeyspace();
        else otherwise(Value);
    }
}
