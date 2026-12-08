using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTable>))]
public sealed class XAmzTargetUpdateTable : OpenStringEnum<XAmzTargetUpdateTable>
{
    private XAmzTargetUpdateTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTable KeyspacesServiceUpdateTable = new("KeyspacesService.UpdateTable");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceUpdateTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceUpdateTable => onKeyspacesServiceUpdateTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceUpdateTable, Action<string> otherwise)
    {
        if (this == KeyspacesServiceUpdateTable) onKeyspacesServiceUpdateTable();
        else otherwise(Value);
    }
}
