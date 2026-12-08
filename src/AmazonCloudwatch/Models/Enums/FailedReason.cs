using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The reason why this status event could not be processed, such as throttling or validation errors.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailedReason>))]
public sealed class FailedReason : OpenStringEnum<FailedReason>
{
    private FailedReason(string value) : base(value)
    {
    }

    public static readonly FailedReason Throttled = new("THROTTLED");

    public static readonly FailedReason InternalError = new("INTERNAL_ERROR");

    public static readonly FailedReason ValidationError = new("VALIDATION_ERROR");

    public TResult Match<TResult>(Func<TResult> onThrottled,
        Func<TResult> onInternalError,
        Func<TResult> onValidationError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Throttled => onThrottled(),
            _ when this == InternalError => onInternalError(),
            _ when this == ValidationError => onValidationError(),
            _ => otherwise(Value)
        };

    public void Match(Action onThrottled, Action onInternalError, Action onValidationError, Action<string> otherwise)
    {
        if (this == Throttled) onThrottled();
        else if (this == InternalError) onInternalError();
        else if (this == ValidationError) onValidationError();
        else otherwise(Value);
    }
}
