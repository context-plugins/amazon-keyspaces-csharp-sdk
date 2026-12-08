using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record GetTypeResponse
{
    /// <summary>
    /// The name of the keyspace that contains this type.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the type.
    /// </summary>
    [JsonPropertyName("typeName")]
    public required string TypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The names and types that define this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDefinitions")]
    public IReadOnlyList<FieldDefinition>? FieldDefinitions { get; init; }

    /// <summary>
    /// The timestamp that shows when this type was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTimestamp")]
    public DateTimeOffset? LastModifiedTimestamp { get; init; }

    /// <summary>
    /// The status of this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The tables that use this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directReferringTables")]
    public IReadOnlyList<string>? DirectReferringTables { get; init; }

    /// <summary>
    /// The types that use this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directParentTypes")]
    public IReadOnlyList<string>? DirectParentTypes { get; init; }

    /// <summary>
    /// The level of nesting implemented for this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxNestingDepth")]
    public int? MaxNestingDepth { get; init; }

    /// <summary>
    /// The unique identifier of the keyspace that contains this type in the format of an Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("keyspaceArn")]
    public required string KeyspaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTypeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && TypeName.ValueEquals(other.TypeName)
            && FieldDefinitions.ValueEquals(other.FieldDefinitions)
            && LastModifiedTimestamp.ValueEquals(other.LastModifiedTimestamp)
            && Status.ValueEquals(other.Status)
            && DirectReferringTables.ValueEquals(other.DirectReferringTables)
            && DirectParentTypes.ValueEquals(other.DirectParentTypes)
            && MaxNestingDepth.ValueEquals(other.MaxNestingDepth)
            && KeyspaceArn.ValueEquals(other.KeyspaceArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyspaceName);
        hash.AddValue(TypeName);
        hash.AddValue(FieldDefinitions);
        hash.AddValue(LastModifiedTimestamp);
        hash.AddValue(Status);
        hash.AddValue(DirectReferringTables);
        hash.AddValue(DirectParentTypes);
        hash.AddValue(MaxNestingDepth);
        hash.AddValue(KeyspaceArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
