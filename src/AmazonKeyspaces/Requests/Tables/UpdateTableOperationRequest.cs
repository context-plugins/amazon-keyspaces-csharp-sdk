using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Tables;

/// <summary>
/// The inputs of the UpdateTable operation.
/// </summary>
public sealed record UpdateTableOperationRequest
{
    public required XAmzTargetUpdateTable XAmzTarget { get; init; }
}
