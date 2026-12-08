using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchMetricsApi>))]
public sealed class XAmzTargetAmazonCloudWatchMetricsApi : OpenStringEnum<XAmzTargetAmazonCloudWatchMetricsApi>
{
    private XAmzTargetAmazonCloudWatchMetricsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchMetricsApi GraniteServiceVersion20100801ListMetrics = new(
        "GraniteServiceVersion20100801.ListMetrics");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801ListMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801ListMetrics => onGraniteServiceVersion20100801ListMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801ListMetrics, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801ListMetrics) onGraniteServiceVersion20100801ListMetrics();
        else otherwise(Value);
    }
}
