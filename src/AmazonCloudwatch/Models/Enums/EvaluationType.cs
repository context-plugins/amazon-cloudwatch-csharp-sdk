using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Displays whether this budget report is for a period-based SLO or a request-based SLO.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationType>))]
public sealed class EvaluationType : OpenStringEnum<EvaluationType>
{
    private EvaluationType(string value) : base(value)
    {
    }

    public static readonly EvaluationType PeriodBased = new("PeriodBased");

    public static readonly EvaluationType RequestBased = new("RequestBased");

    public TResult Match<TResult>(Func<TResult> onPeriodBased,
        Func<TResult> onRequestBased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PeriodBased => onPeriodBased(),
            _ when this == RequestBased => onRequestBased(),
            _ => otherwise(Value)
        };

    public void Match(Action onPeriodBased, Action onRequestBased, Action<string> otherwise)
    {
        if (this == PeriodBased) onPeriodBased();
        else if (this == RequestBased) onRequestBased();
        else otherwise(Value);
    }
}
