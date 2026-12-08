using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies how often the anomaly detector runs and look for anomalies.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationFrequencyLogsAnomalyDetector>))]
public sealed class EvaluationFrequencyLogsAnomalyDetector : OpenStringEnum<EvaluationFrequencyLogsAnomalyDetector>
{
    private EvaluationFrequencyLogsAnomalyDetector(string value) : base(value)
    {
    }

    public static readonly EvaluationFrequencyLogsAnomalyDetector OneMin = new("ONE_MIN");

    public static readonly EvaluationFrequencyLogsAnomalyDetector FiveMin = new("FIVE_MIN");

    public static readonly EvaluationFrequencyLogsAnomalyDetector TenMin = new("TEN_MIN");

    public static readonly EvaluationFrequencyLogsAnomalyDetector FifteenMin = new("FIFTEEN_MIN");

    public static readonly EvaluationFrequencyLogsAnomalyDetector ThirtyMin = new("THIRTY_MIN");

    public static readonly EvaluationFrequencyLogsAnomalyDetector OneHour = new("ONE_HOUR");

    public TResult Match<TResult>(Func<TResult> onOneMin,
        Func<TResult> onFiveMin,
        Func<TResult> onTenMin,
        Func<TResult> onFifteenMin,
        Func<TResult> onThirtyMin,
        Func<TResult> onOneHour,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneMin => onOneMin(),
            _ when this == FiveMin => onFiveMin(),
            _ when this == TenMin => onTenMin(),
            _ when this == FifteenMin => onFifteenMin(),
            _ when this == ThirtyMin => onThirtyMin(),
            _ when this == OneHour => onOneHour(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneMin,
        Action onFiveMin,
        Action onTenMin,
        Action onFifteenMin,
        Action onThirtyMin,
        Action onOneHour,
        Action<string> otherwise)
    {
        if (this == OneMin) onOneMin();
        else if (this == FiveMin) onFiveMin();
        else if (this == TenMin) onTenMin();
        else if (this == FifteenMin) onFifteenMin();
        else if (this == ThirtyMin) onThirtyMin();
        else if (this == OneHour) onOneHour();
        else otherwise(Value);
    }
}
