using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The arithmetic operation to use when comparing the specified statistic and threshold. The specified statistic value is used as the first operand.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperator>))]
public sealed class ComparisonOperator : OpenStringEnum<ComparisonOperator>
{
    private ComparisonOperator(string value) : base(value)
    {
    }

    public static readonly ComparisonOperator GreaterThanOrEqualToThreshold = new("GreaterThanOrEqualToThreshold");

    public static readonly ComparisonOperator GreaterThanThreshold = new("GreaterThanThreshold");

    public static readonly ComparisonOperator LessThanThreshold = new("LessThanThreshold");

    public static readonly ComparisonOperator LessThanOrEqualToThreshold = new("LessThanOrEqualToThreshold");

    public static readonly ComparisonOperator LessThanLowerOrGreaterThanUpperThreshold = new(
        "LessThanLowerOrGreaterThanUpperThreshold");

    public static readonly ComparisonOperator LessThanLowerThreshold = new("LessThanLowerThreshold");

    public static readonly ComparisonOperator GreaterThanUpperThreshold = new("GreaterThanUpperThreshold");

    public TResult Match<TResult>(Func<TResult> onGreaterThanOrEqualToThreshold,
        Func<TResult> onGreaterThanThreshold,
        Func<TResult> onLessThanThreshold,
        Func<TResult> onLessThanOrEqualToThreshold,
        Func<TResult> onLessThanLowerOrGreaterThanUpperThreshold,
        Func<TResult> onLessThanLowerThreshold,
        Func<TResult> onGreaterThanUpperThreshold,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThanOrEqualToThreshold => onGreaterThanOrEqualToThreshold(),
            _ when this == GreaterThanThreshold => onGreaterThanThreshold(),
            _ when this == LessThanThreshold => onLessThanThreshold(),
            _ when this == LessThanOrEqualToThreshold => onLessThanOrEqualToThreshold(),
            _ when this == LessThanLowerOrGreaterThanUpperThreshold => onLessThanLowerOrGreaterThanUpperThreshold(),
            _ when this == LessThanLowerThreshold => onLessThanLowerThreshold(),
            _ when this == GreaterThanUpperThreshold => onGreaterThanUpperThreshold(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThanOrEqualToThreshold,
        Action onGreaterThanThreshold,
        Action onLessThanThreshold,
        Action onLessThanOrEqualToThreshold,
        Action onLessThanLowerOrGreaterThanUpperThreshold,
        Action onLessThanLowerThreshold,
        Action onGreaterThanUpperThreshold,
        Action<string> otherwise)
    {
        if (this == GreaterThanOrEqualToThreshold) onGreaterThanOrEqualToThreshold();
        else if (this == GreaterThanThreshold) onGreaterThanThreshold();
        else if (this == LessThanThreshold) onLessThanThreshold();
        else if (this == LessThanOrEqualToThreshold) onLessThanOrEqualToThreshold();
        else if (this == LessThanLowerOrGreaterThanUpperThreshold) onLessThanLowerOrGreaterThanUpperThreshold();
        else if (this == LessThanLowerThreshold) onLessThanLowerThreshold();
        else if (this == GreaterThanUpperThreshold) onGreaterThanUpperThreshold();
        else otherwise(Value);
    }
}
