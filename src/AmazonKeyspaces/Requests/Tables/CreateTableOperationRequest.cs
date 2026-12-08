using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Requests.Tables;

/// <summary>
/// The inputs of the CreateTable operation.
/// </summary>
public sealed record CreateTableOperationRequest
{
    public required XAmzTargetAmazonKeyspacesTablesApi XAmzTarget { get; init; }
}
