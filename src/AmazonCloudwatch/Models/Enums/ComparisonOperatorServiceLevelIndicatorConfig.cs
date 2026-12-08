using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The arithmetic operation to use when comparing the specified metric to the threshold. This is not required if CreateRecommendedSlo is set to true.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperatorServiceLevelIndicatorConfig>))]
public sealed class ComparisonOperatorServiceLevelIndicatorConfig : OpenStringEnum<ComparisonOperatorServiceLevelIndicatorConfig>
{
    private ComparisonOperatorServiceLevelIndicatorConfig(string value) : base(value)
    {
    }

    public static readonly ComparisonOperatorServiceLevelIndicatorConfig GreaterThanOrEqualTo = new(
        "GreaterThanOrEqualTo");

    public static readonly ComparisonOperatorServiceLevelIndicatorConfig GreaterThan = new("GreaterThan");

    public static readonly ComparisonOperatorServiceLevelIndicatorConfig LessThan = new("LessThan");

    public static readonly ComparisonOperatorServiceLevelIndicatorConfig LessThanOrEqualTo = new("LessThanOrEqualTo");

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
