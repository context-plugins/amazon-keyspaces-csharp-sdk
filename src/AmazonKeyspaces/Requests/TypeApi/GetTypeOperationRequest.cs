using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.TypeApi;

/// <summary>
/// The inputs of the GetType operation.
/// </summary>
public sealed record GetTypeOperationRequest
{
    public required XAmzTargetGetType XAmzTarget { get; init; }
}
