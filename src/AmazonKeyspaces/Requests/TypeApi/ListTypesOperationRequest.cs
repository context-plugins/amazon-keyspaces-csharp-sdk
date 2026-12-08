using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.TypeApi;

/// <summary>
/// The inputs of the ListTypes operation.
/// </summary>
public sealed record ListTypesOperationRequest
{
    public required XAmzTargetListTypes XAmzTarget { get; init; }
}
