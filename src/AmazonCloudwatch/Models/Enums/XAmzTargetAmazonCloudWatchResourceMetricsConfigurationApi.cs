using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi>))]
public sealed class XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi : OpenStringEnum<XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi>
{
    private XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi GraniteServiceVersion20100801CreateResourceMetricsConfiguration = new(
        "GraniteServiceVersion20100801.CreateResourceMetricsConfiguration");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801CreateResourceMetricsConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801CreateResourceMetricsConfiguration => onGraniteServiceVersion20100801CreateResourceMetricsConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801CreateResourceMetricsConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801CreateResourceMetricsConfiguration) onGraniteServiceVersion20100801CreateResourceMetricsConfiguration();
        else otherwise(Value);
    }
}
