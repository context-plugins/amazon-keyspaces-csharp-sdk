using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Extensions;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Models;

public record CreateTypeRequest
{
    /// <summary>
    /// The name of the keyspace.
    /// </summary>
    [JsonPropertyName("keyspaceName")]
    public required string KeyspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the user-defined type. UDT names must contain 48 characters or less, must begin with an alphabetic character, and can only contain alpha-numeric characters and underscores. Amazon Keyspaces converts upper case characters automatically into lower case characters. Alternatively, you can declare a UDT name in double quotes. When declaring a UDT name inside double quotes, Amazon Keyspaces preserves upper casing and allows special characters. You can also use double quotes as part of the name when you create the UDT, but you must escape each double quote character with an additional dou
    /// </summary>
    [JsonPropertyName("typeName")]
    public required string TypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The field definitions, consisting of names and types, that define this type.
    /// </summary>
    [JsonPropertyName("fieldDefinitions")]
    public required IReadOnlyList<FieldDefinition> FieldDefinitions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTypeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyspaceName.ValueEquals(other.KeyspaceName)
            && TypeName.ValueEquals(other.TypeName)
            && FieldDefinitions.ValueEquals(other.FieldDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyspaceName);
        hash.AddValue(TypeName);
        hash.AddValue(FieldDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
