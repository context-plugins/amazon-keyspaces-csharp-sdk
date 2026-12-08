using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTables>))]
public sealed class XAmzTargetListTables : OpenStringEnum<XAmzTargetListTables>
{
    private XAmzTargetListTables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTables KeyspacesServiceListTables = new("KeyspacesService.ListTables");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceListTables, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceListTables => onKeyspacesServiceListTables(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceListTables, Action<string> otherwise)
    {
        if (this == KeyspacesServiceListTables) onKeyspacesServiceListTables();
        else otherwise(Value);
    }
}
