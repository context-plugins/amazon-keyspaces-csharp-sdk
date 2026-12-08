using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Tables;

/// <summary>
/// The inputs of the GetTable operation.
/// </summary>
public sealed record GetTableOperationRequest
{
    public required XAmzTargetGetTable XAmzTarget { get; init; }
}
