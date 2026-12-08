using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRestoreTable>))]
public sealed class XAmzTargetRestoreTable : OpenStringEnum<XAmzTargetRestoreTable>
{
    private XAmzTargetRestoreTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRestoreTable KeyspacesServiceRestoreTable = new("KeyspacesService.RestoreTable");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceRestoreTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceRestoreTable => onKeyspacesServiceRestoreTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceRestoreTable, Action<string> otherwise)
    {
        if (this == KeyspacesServiceRestoreTable) onKeyspacesServiceRestoreTable();
        else otherwise(Value);
    }
}
