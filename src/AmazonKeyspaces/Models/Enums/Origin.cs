using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

/// <summary>
/// The origin or source of this change data capture record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Origin>))]
public sealed class Origin : OpenStringEnum<Origin>
{
    private Origin(string value) : base(value)
    {
    }

    public static readonly Origin User = new("USER");

    public static readonly Origin Replication = new("REPLICATION");

    public static readonly Origin Ttl = new("TTL");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onReplication,
        Func<TResult> onTtl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Replication => onReplication(),
            _ when this == Ttl => onTtl(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onReplication, Action onTtl, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Replication) onReplication();
        else if (this == Ttl) onTtl();
        else otherwise(Value);
    }
}
