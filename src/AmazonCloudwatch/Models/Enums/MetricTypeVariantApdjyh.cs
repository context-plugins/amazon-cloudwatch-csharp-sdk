using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If the SLO is to monitor either the LATENCY or AVAILABILITY metric that Application Signals collects, use this field to specify which of those metrics is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricTypeVariantApdjyh>))]
public sealed class MetricTypeVariantApdjyh : OpenStringEnum<MetricTypeVariantApdjyh>
{
    private MetricTypeVariantApdjyh(string value) : base(value)
    {
    }

    public static readonly MetricTypeVariantApdjyh Latency = new("LATENCY");

    public static readonly MetricTypeVariantApdjyh Availability = new("AVAILABILITY");

    public TResult Match<TResult>(Func<TResult> onLatency,
        Func<TResult> onAvailability,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Latency => onLatency(),
            _ when this == Availability => onAvailability(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatency, Action onAvailability, Action<string> otherwise)
    {
        if (this == Latency) onLatency();
        else if (this == Availability) onAvailability();
        else otherwise(Value);
    }
}
