using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Indicates the current state of this anomaly. If it is still being treated as an anomaly, the value is Active. If you have suppressed this anomaly by using the UpdateAnomaly operation, the value is Suppressed. If this behavior is now considered to be normal, the value is Baseline.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonCloudWatchOperationsApi>))]
public sealed class StateAmazonCloudWatchOperationsApi : OpenStringEnum<StateAmazonCloudWatchOperationsApi>
{
    private StateAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonCloudWatchOperationsApi Active = new("Active");

    public static readonly StateAmazonCloudWatchOperationsApi Suppressed = new("Suppressed");

    public static readonly StateAmazonCloudWatchOperationsApi Baseline = new("Baseline");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onSuppressed,
        Func<TResult> onBaseline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Suppressed => onSuppressed(),
            _ when this == Baseline => onBaseline(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onSuppressed, Action onBaseline, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Suppressed) onSuppressed();
        else if (this == Baseline) onBaseline();
        else otherwise(Value);
    }
}
