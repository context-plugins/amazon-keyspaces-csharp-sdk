using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Keyspaces;

/// <summary>
/// The inputs of the ListKeyspaces operation.
/// </summary>
public sealed record ListKeyspacesOperationRequest
{
    public required XAmzTargetListKeyspaces XAmzTarget { get; init; }
}
