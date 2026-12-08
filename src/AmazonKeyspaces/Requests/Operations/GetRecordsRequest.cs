using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Operations;

/// <summary>
/// The inputs of the GetRecords operation.
/// </summary>
public sealed record GetRecordsRequest
{
    public required XAmzTargetGetRecords XAmzTarget { get; init; }
}
