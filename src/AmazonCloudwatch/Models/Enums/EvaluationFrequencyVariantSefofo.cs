using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies how often the anomaly detector runs and look for anomalies. Set this value according to the frequency that the log group receives new logs. For example, if the log group receives new log events every 10 minutes, then setting evaluationFrequency to FIFTEEN_MIN might be appropriate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationFrequencyVariantSefofo>))]
public sealed class EvaluationFrequencyVariantSefofo : OpenStringEnum<EvaluationFrequencyVariantSefofo>
{
    private EvaluationFrequencyVariantSefofo(string value) : base(value)
    {
    }

    public static readonly EvaluationFrequencyVariantSefofo OneMin = new("ONE_MIN");

    public static readonly EvaluationFrequencyVariantSefofo FiveMin = new("FIVE_MIN");

    public static readonly EvaluationFrequencyVariantSefofo TenMin = new("TEN_MIN");

    public static readonly EvaluationFrequencyVariantSefofo FifteenMin = new("FIFTEEN_MIN");

    public static readonly EvaluationFrequencyVariantSefofo ThirtyMin = new("THIRTY_MIN");

    public static readonly EvaluationFrequencyVariantSefofo OneHour = new("ONE_HOUR");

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
