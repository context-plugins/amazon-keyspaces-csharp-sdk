using System;
using System.Text.Json.Serialization;
using AmazonKeyspaces.Core.Enum;

namespace AmazonKeyspaces.Models.Enums;

/// <summary>
/// The format of the data records in this stream. Currently, this can be one of the following options: NEW_AND_OLD_IMAGES - both versions of the row, before and after the change. This is the default. NEW_IMAGE - the version of the row after the change. OLD_IMAGE - the version of the row before the change. KEYS_ONLY - the partition and clustering keys of the row that was changed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamViewType>))]
public sealed class StreamViewType : OpenStringEnum<StreamViewType>
{
    private StreamViewType(string value) : base(value)
    {
    }

    public static readonly StreamViewType NewImage = new("NEW_IMAGE");

    public static readonly StreamViewType OldImage = new("OLD_IMAGE");

    public static readonly StreamViewType NewAndOldImages = new("NEW_AND_OLD_IMAGES");

    public static readonly StreamViewType KeysOnly = new("KEYS_ONLY");

    public TResult Match<TResult>(Func<TResult> onNewImage,
        Func<TResult> onOldImage,
        Func<TResult> onNewAndOldImages,
        Func<TResult> onKeysOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NewImage => onNewImage(),
            _ when this == OldImage => onOldImage(),
            _ when this == NewAndOldImages => onNewAndOldImages(),
            _ when this == KeysOnly => onKeysOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onNewImage,
        Action onOldImage,
        Action onNewAndOldImages,
        Action onKeysOnly,
        Action<string> otherwise)
    {
        if (this == NewImage) onNewImage();
        else if (this == OldImage) onOldImage();
        else if (this == NewAndOldImages) onNewAndOldImages();
        else if (this == KeysOnly) onKeysOnly();
        else otherwise(Value);
    }
}
