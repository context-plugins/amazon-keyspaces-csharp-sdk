using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonKeyspacesTypeApi>))]
public sealed class XAmzTargetAmazonKeyspacesTypeApi : OpenStringEnum<XAmzTargetAmazonKeyspacesTypeApi>
{
    private XAmzTargetAmazonKeyspacesTypeApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonKeyspacesTypeApi KeyspacesServiceCreateType = new(
        "KeyspacesService.CreateType");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceCreateType, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyspacesServiceCreateType => onKeyspacesServiceCreateType(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceCreateType, Action<string> otherwise)
    {
        if (this == KeyspacesServiceCreateType) onKeyspacesServiceCreateType();
        else otherwise(Value);
    }
}
