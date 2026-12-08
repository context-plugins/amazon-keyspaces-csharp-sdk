using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Operations;

/// <summary>
/// The inputs of the GetTableAutoScalingSettings operation.
/// </summary>
public sealed record GetTableAutoScalingSettingsOperationRequest
{
    public required XAmzTargetAmazonKeyspacesOperationsApi XAmzTarget { get; init; }
}
