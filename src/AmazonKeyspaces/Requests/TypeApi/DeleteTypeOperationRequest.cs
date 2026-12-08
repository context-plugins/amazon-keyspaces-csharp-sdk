using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.TypeApi;

/// <summary>
/// The inputs of the DeleteType operation.
/// </summary>
public sealed record DeleteTypeOperationRequest
{
    public required XAmzTargetDeleteType XAmzTarget { get; init; }
}
