using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If the SLO monitors either the LATENCY or AVAILABILITY metric that Application Signals collects, this field displays which of those metrics is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricType>))]
public sealed class MetricType : OpenStringEnum<MetricType>
{
    private MetricType(string value) : base(value)
    {
    }

    public static readonly MetricType Latency = new("LATENCY");

    public static readonly MetricType Availability = new("AVAILABILITY");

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
