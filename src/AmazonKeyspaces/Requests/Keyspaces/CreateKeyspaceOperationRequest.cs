using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Keyspaces;

/// <summary>
/// The inputs of the CreateKeyspace operation.
/// </summary>
public sealed record CreateKeyspaceOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
