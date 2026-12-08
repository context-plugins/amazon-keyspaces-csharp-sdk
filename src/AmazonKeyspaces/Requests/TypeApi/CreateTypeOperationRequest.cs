using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.TypeApi;

/// <summary>
/// The inputs of the CreateType operation.
/// </summary>
public sealed record CreateTypeOperationRequest
{
    public required XAmzTargetAmazonKeyspacesTypeApi XAmzTarget { get; init; }
}
