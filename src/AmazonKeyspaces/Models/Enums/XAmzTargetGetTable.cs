using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTable>))]
public sealed class XAmzTargetGetTable : OpenStringEnum<XAmzTargetGetTable>
{
    private XAmzTargetGetTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTable KeyspacesServiceGetTable = new("KeyspacesService.GetTable");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceGetTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceGetTable => onKeyspacesServiceGetTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceGetTable, Action<string> otherwise)
    {
        if (this == KeyspacesServiceGetTable) onKeyspacesServiceGetTable();
        else otherwise(Value);
    }
}
