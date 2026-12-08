using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record InternalServerExceptionError
{
    /// <summary>
    /// An internal service error occurred. Retry your request. If the problem persists, contact Amazon Web Services Support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
