using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Keyspaces;

/// <summary>
/// The inputs of the GetKeyspace operation.
/// </summary>
public sealed record GetKeyspaceOperationRequest
{
    public required XAmzTargetGetKeyspace XAmzTarget { get; init; }
}
