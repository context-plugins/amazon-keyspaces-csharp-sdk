using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Operations;

/// <summary>
/// The inputs of the ListStreams operation.
/// </summary>
public sealed record ListStreamsRequest
{
    public required XAmzTargetListStreams XAmzTarget { get; init; }
}
