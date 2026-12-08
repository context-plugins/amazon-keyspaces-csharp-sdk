using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonKeyspacesOperationsApi>))]
public sealed class XAmzTargetAmazonKeyspacesOperationsApi : OpenStringEnum<XAmzTargetAmazonKeyspacesOperationsApi>
{
    private XAmzTargetAmazonKeyspacesOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonKeyspacesOperationsApi KeyspacesServiceGetTableAutoScalingSettings = new(
        "KeyspacesService.GetTableAutoScalingSettings");

    public TResult Match<TResult>(Func<TResult> onKeyspacesServiceGetTableAutoScalingSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KeyspacesServiceGetTableAutoScalingSettings => onKeyspacesServiceGetTableAutoScalingSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyspacesServiceGetTableAutoScalingSettings, Action<string> otherwise)
    {
        if (this == KeyspacesServiceGetTableAutoScalingSettings) onKeyspacesServiceGetTableAutoScalingSettings();
        else otherwise(Value);
    }
}
