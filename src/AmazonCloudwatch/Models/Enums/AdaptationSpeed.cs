using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The speed at which the anomaly detection model adapts to sustained changes in the metric's baseline. Faster adaptation lets the model track shifting workloads sooner, but increases the chance that the model treats a real, lasting change as normal. Valid values: FAST - The model adapts quickly to sustained changes in the baseline. NORMAL - The model adapts at a moderate pace. This is the default value. SLOW - The model adapts slowly, reducing the risk of treating a real change as normal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdaptationSpeed>))]
public sealed class AdaptationSpeed : OpenStringEnum<AdaptationSpeed>
{
    private AdaptationSpeed(string value) : base(value)
    {
    }

    public static readonly AdaptationSpeed Fast = new("FAST");

    public static readonly AdaptationSpeed Normal = new("NORMAL");

    public static readonly AdaptationSpeed Slow = new("SLOW");

    public TResult Match<TResult>(Func<TResult> onFast,
        Func<TResult> onNormal,
        Func<TResult> onSlow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fast => onFast(),
            _ when this == Normal => onNormal(),
            _ when this == Slow => onSlow(),
            _ => otherwise(Value)
        };

    public void Match(Action onFast, Action onNormal, Action onSlow, Action<string> otherwise)
    {
        if (this == Fast) onFast();
        else if (this == Normal) onNormal();
        else if (this == Slow) onSlow();
        else otherwise(Value);
    }
}
