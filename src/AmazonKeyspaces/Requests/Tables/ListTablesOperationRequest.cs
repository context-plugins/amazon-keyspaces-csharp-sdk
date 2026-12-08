using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Tables;

/// <summary>
/// The inputs of the ListTables operation.
/// </summary>
public sealed record ListTablesOperationRequest
{
    public required XAmzTargetListTables XAmzTarget { get; init; }
}
