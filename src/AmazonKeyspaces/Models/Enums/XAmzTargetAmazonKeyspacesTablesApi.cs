using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonKeyspacesTablesApi>))]
public sealed class XAmzTargetAmazonKeyspacesTablesApi : OpenStringEnum<XAmzTargetAmazonKeyspacesTablesApi>
{
    private XAmzTargetAmazonKeyspacesTablesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonKeyspacesTablesApi KeyspacesServiceCreateTable = new(
        "KeyspacesService.CreateTable");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceCreateTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceCreateTable => onKeyspacesServiceCreateTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceCreateTable, Action<string> otherwise)
    {
        if (this == KeyspacesServiceCreateTable) onKeyspacesServiceCreateTable();
        else otherwise(Value);
    }
}
