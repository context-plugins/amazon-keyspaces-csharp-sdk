using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Keyspaces;

/// <summary>
/// The inputs of the DeleteKeyspace operation.
/// </summary>
public sealed record DeleteKeyspaceOperationRequest
{
    public required XAmzTargetDeleteKeyspace XAmzTarget { get; init; }
}
