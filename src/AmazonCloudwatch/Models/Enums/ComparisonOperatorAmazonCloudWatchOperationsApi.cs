using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The arithmetic operation used when comparing the specified metric to the threshold.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperatorAmazonCloudWatchOperationsApi>))]
public sealed class ComparisonOperatorAmazonCloudWatchOperationsApi : OpenStringEnum<ComparisonOperatorAmazonCloudWatchOperationsApi>
{
    private ComparisonOperatorAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly ComparisonOperatorAmazonCloudWatchOperationsApi GreaterThanOrEqualTo = new(
        "GreaterThanOrEqualTo");

    public static readonly ComparisonOperatorAmazonCloudWatchOperationsApi GreaterThan = new("GreaterThan");

    public static readonly ComparisonOperatorAmazonCloudWatchOperationsApi LessThan = new("LessThan");

    public static readonly ComparisonOperatorAmazonCloudWatchOperationsApi LessThanOrEqualTo = new("LessThanOrEqualTo");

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
