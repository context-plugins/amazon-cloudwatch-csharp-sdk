using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The arithmetic operation to use when comparing the specified metric to the threshold. This parameter is required if this SLO is tracking the Latency metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperatorRequestBasedServiceLevelIndicatorConfig>))]
public sealed class ComparisonOperatorRequestBasedServiceLevelIndicatorConfig : OpenStringEnum<ComparisonOperatorRequestBasedServiceLevelIndicatorConfig>
{
    private ComparisonOperatorRequestBasedServiceLevelIndicatorConfig(string value) : base(value)
    {
    }

    public static readonly ComparisonOperatorRequestBasedServiceLevelIndicatorConfig GreaterThanOrEqualTo = new(
        "GreaterThanOrEqualTo");

    public static readonly ComparisonOperatorRequestBasedServiceLevelIndicatorConfig GreaterThan = new("GreaterThan");

    public static readonly ComparisonOperatorRequestBasedServiceLevelIndicatorConfig LessThan = new("LessThan");

    public static readonly ComparisonOperatorRequestBasedServiceLevelIndicatorConfig LessThanOrEqualTo = new(
        "LessThanOrEqualTo");

    public TResult Match<TResult>(Func<TResult> onGreaterThanOrEqualTo,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanOrEqualTo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThanOrEqualTo => onGreaterThanOrEqualTo(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanOrEqualTo => onLessThanOrEqualTo(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThanOrEqualTo,
        Action onGreaterThan,
        Action onLessThan,
        Action onLessThanOrEqualTo,
        Action<string> otherwise)
    {
        if (this == GreaterThanOrEqualTo) onGreaterThanOrEqualTo();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanOrEqualTo) onLessThanOrEqualTo();
        else otherwise(Value);
    }
}
