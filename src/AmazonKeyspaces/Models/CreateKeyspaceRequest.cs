using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record CreateKeyspaceRequest
{
    /// <summary>
    /// The name of the keyspace to be created.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key-value pair tags to be attached to the keyspace. For more information, see Adding tags and labels to Amazon Keyspaces resources in the Amazon Keyspaces Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationSpecification")]
    public ReplicationSpecification? ReplicationSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateKeyspaceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && Tags.ValueEquals(other.Tags)
            && ReplicationSpecification.ValueEquals(other.ReplicationSpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyspaceName);
        hash.AddValue(Tags);
        hash.AddValue(ReplicationSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
