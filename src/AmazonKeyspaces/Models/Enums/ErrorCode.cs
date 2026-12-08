using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

/// <summary>
/// An error occurred validating your request. See the error message for details.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode InvalidFormat = new("InvalidFormat");

    public static readonly ErrorCode TrimmedDataAccess = new("TrimmedDataAccess");

    public static readonly ErrorCode ExpiredIterator = new("ExpiredIterator");

    public static readonly ErrorCode ExpiredNextToken = new("ExpiredNextToken");

    public TResult Match<TResult>(Func<TResult> onInvalidFormat,
        Func<TResult> onTrimmedDataAccess,
        Func<TResult> onExpiredIterator,
        Func<TResult> onExpiredNextToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidFormat => onInvalidFormat(),
            _ when this == TrimmedDataAccess => onTrimmedDataAccess(),
            _ when this == ExpiredIterator => onExpiredIterator(),
            _ when this == ExpiredNextToken => onExpiredNextToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidFormat,
        Action onTrimmedDataAccess,
        Action onExpiredIterator,
        Action onExpiredNextToken,
        Action<string> otherwise)
    {
        if (this == InvalidFormat) onInvalidFormat();
        else if (this == TrimmedDataAccess) onTrimmedDataAccess();
        else if (this == ExpiredIterator) onExpiredIterator();
        else if (this == ExpiredNextToken) onExpiredNextToken();
        else otherwise(Value);
    }
}
