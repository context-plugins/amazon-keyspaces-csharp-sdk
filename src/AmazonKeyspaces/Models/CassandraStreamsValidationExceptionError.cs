using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;
using AmazonKeyspaces.Models.Enums;

namespace AmazonKeyspaces.Models;

public record CassandraStreamsValidationExceptionError
{
    /// <summary>
    /// The input fails to satisfy the constraints specified by the service. Check the error details and modify your request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// An error occurred validating your request. See the error message for details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorCode")]
    public ErrorCode? ErrorCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
