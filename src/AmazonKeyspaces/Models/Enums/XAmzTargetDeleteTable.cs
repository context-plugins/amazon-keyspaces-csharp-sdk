using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTable>))]
public sealed class XAmzTargetDeleteTable : OpenStringEnum<XAmzTargetDeleteTable>
{
    private XAmzTargetDeleteTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTable KeyspacesServiceDeleteTable = new("KeyspacesService.DeleteTable");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceDeleteTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceDeleteTable => onKeyspacesServiceDeleteTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceDeleteTable, Action<string> otherwise)
    {
        if (this == KeyspacesServiceDeleteTable) onKeyspacesServiceDeleteTable();
        else otherwise(Value);
    }
}
