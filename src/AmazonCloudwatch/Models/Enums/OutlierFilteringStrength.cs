using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The aggressiveness with which CloudWatch filters outliers from the metric data that the anomaly detection model uses. Stronger filtering excludes more extreme values, which can produce a tighter band of expected values but may also suppress legitimate spikes. Valid values: MINIMAL - Excludes only the most extreme outliers. MODERATE - Excludes a moderate range of outliers. This is the default value. STRICT - Excludes a wider range of outliers, which can suppress legitimate spikes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutlierFilteringStrength>))]
public sealed class OutlierFilteringStrength : OpenStringEnum<OutlierFilteringStrength>
{
    private OutlierFilteringStrength(string value) : base(value)
    {
    }

    public static readonly OutlierFilteringStrength Minimal = new("MINIMAL");

    public static readonly OutlierFilteringStrength Moderate = new("MODERATE");

    public static readonly OutlierFilteringStrength Strict = new("STRICT");

    public TResult Match<TResult>(Func<TResult> onMinimal,
        Func<TResult> onModerate,
        Func<TResult> onStrict,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Minimal => onMinimal(),
            _ when this == Moderate => onModerate(),
            _ when this == Strict => onStrict(),
            _ => otherwise(Value)
        };

    public void Match(Action onMinimal, Action onModerate, Action onStrict, Action<string> otherwise)
    {
        if (this == Minimal) onMinimal();
        else if (this == Moderate) onModerate();
        else if (this == Strict) onStrict();
        else otherwise(Value);
    }
}
