using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of error that caused the rejection of the entity when calling PutLogEvents.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorType>))]
public sealed class ErrorType : OpenStringEnum<ErrorType>
{
    private ErrorType(string value) : base(value)
    {
    }

    public static readonly ErrorType InvalidEntity = new("InvalidEntity");

    public static readonly ErrorType InvalidTypeValue = new("InvalidTypeValue");

    public static readonly ErrorType InvalidKeyAttributes = new("InvalidKeyAttributes");

    public static readonly ErrorType InvalidAttributes = new("InvalidAttributes");

    public static readonly ErrorType EntitySizeTooLarge = new("EntitySizeTooLarge");

    public static readonly ErrorType UnsupportedLogGroupType = new("UnsupportedLogGroupType");

    public static readonly ErrorType MissingRequiredFields = new("MissingRequiredFields");

    public TResult Match<TResult>(Func<TResult> onInvalidEntity,
        Func<TResult> onInvalidTypeValue,
        Func<TResult> onInvalidKeyAttributes,
        Func<TResult> onInvalidAttributes,
        Func<TResult> onEntitySizeTooLarge,
        Func<TResult> onUnsupportedLogGroupType,
        Func<TResult> onMissingRequiredFields,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidEntity => onInvalidEntity(),
            _ when this == InvalidTypeValue => onInvalidTypeValue(),
            _ when this == InvalidKeyAttributes => onInvalidKeyAttributes(),
            _ when this == InvalidAttributes => onInvalidAttributes(),
            _ when this == EntitySizeTooLarge => onEntitySizeTooLarge(),
            _ when this == UnsupportedLogGroupType => onUnsupportedLogGroupType(),
            _ when this == MissingRequiredFields => onMissingRequiredFields(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidEntity,
        Action onInvalidTypeValue,
        Action onInvalidKeyAttributes,
        Action onInvalidAttributes,
        Action onEntitySizeTooLarge,
        Action onUnsupportedLogGroupType,
        Action onMissingRequiredFields,
        Action<string> otherwise)
    {
        if (this == InvalidEntity) onInvalidEntity();
        else if (this == InvalidTypeValue) onInvalidTypeValue();
        else if (this == InvalidKeyAttributes) onInvalidKeyAttributes();
        else if (this == InvalidAttributes) onInvalidAttributes();
        else if (this == EntitySizeTooLarge) onEntitySizeTooLarge();
        else if (this == UnsupportedLogGroupType) onUnsupportedLogGroupType();
        else if (this == MissingRequiredFields) onMissingRequiredFields();
        else otherwise(Value);
    }
}
