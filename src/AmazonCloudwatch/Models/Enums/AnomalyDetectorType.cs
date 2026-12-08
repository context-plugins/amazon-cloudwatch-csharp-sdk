using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnomalyDetectorType>))]
public sealed class AnomalyDetectorType : OpenStringEnum<AnomalyDetectorType>
{
    private AnomalyDetectorType(string value) : base(value)
    {
    }

    public static readonly AnomalyDetectorType SingleMetric = new("SINGLE_METRIC");

    public static readonly AnomalyDetectorType MetricMath = new("METRIC_MATH");

    public TResult Match<TResult>(Func<TResult> onSingleMetric,
        Func<TResult> onMetricMath,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleMetric => onSingleMetric(),
            _ when this == MetricMath => onMetricMath(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleMetric, Action onMetricMath, Action<string> otherwise)
    {
        if (this == SingleMetric) onSingleMetric();
        else if (this == MetricMath) onMetricMath();
        else otherwise(Value);
    }
}
