using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Tables;

/// <summary>
/// The inputs of the RestoreTable operation.
/// </summary>
public sealed record RestoreTableOperationRequest
{
    public required XAmzTargetRestoreTable XAmzTarget { get; init; }
}
