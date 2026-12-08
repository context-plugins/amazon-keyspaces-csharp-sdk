using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Operations;

/// <summary>
/// The inputs of the GetStream operation.
/// </summary>
public sealed record GetStreamRequest
{
    public required XAmzTargetGetStream XAmzTarget { get; init; }
}
