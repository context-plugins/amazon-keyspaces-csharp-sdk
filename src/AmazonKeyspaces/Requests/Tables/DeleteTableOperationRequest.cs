using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Tables;

/// <summary>
/// The inputs of the DeleteTable operation.
/// </summary>
public sealed record DeleteTableOperationRequest
{
    public required XAmzTargetDeleteTable XAmzTarget { get; init; }
}
