using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// You can specify this parameter if you want to the operation to return only anomalies that are currently either suppressed or unsuppressed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SuppressionState>))]
public sealed class SuppressionState : OpenStringEnum<SuppressionState>
{
    private SuppressionState(string value) : base(value)
    {
    }

    public static readonly SuppressionState Suppressed = new("SUPPRESSED");

    public static readonly SuppressionState Unsuppressed = new("UNSUPPRESSED");

    public TResult Match<TResult>(Func<TResult> onSuppressed,
        Func<TResult> onUnsuppressed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Suppressed => onSuppressed(),
            _ when this == Unsuppressed => onUnsuppressed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuppressed, Action onUnsuppressed, Action<string> otherwise)
    {
        if (this == Suppressed) onSuppressed();
        else if (this == Unsuppressed) onUnsuppressed();
        else otherwise(Value);
    }
}
