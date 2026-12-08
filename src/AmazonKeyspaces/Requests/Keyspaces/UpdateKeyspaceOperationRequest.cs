using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Keyspaces;

/// <summary>
/// The inputs of the UpdateKeyspace operation.
/// </summary>
public sealed record UpdateKeyspaceOperationRequest
{
    public required XAmzTargetUpdateKeyspace XAmzTarget { get; init; }
}
