using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Displays whether this is a period-based SLO or a request-based SLO.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationTypeServiceLevelObjectiveSummary>))]
public sealed class EvaluationTypeServiceLevelObjectiveSummary : OpenStringEnum<EvaluationTypeServiceLevelObjectiveSummary>
{
    private EvaluationTypeServiceLevelObjectiveSummary(string value) : base(value)
    {
    }

    public static readonly EvaluationTypeServiceLevelObjectiveSummary PeriodBased = new("PeriodBased");

    public static readonly EvaluationTypeServiceLevelObjectiveSummary RequestBased = new("RequestBased");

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
