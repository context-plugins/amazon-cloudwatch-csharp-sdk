using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResourceMetricsConfiguration>))]
public sealed class XAmzTargetGetResourceMetricsConfiguration : OpenStringEnum<XAmzTargetGetResourceMetricsConfiguration>
{
    private XAmzTargetGetResourceMetricsConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResourceMetricsConfiguration GraniteServiceVersion20100801GetResourceMetricsConfiguration = new(
        "GraniteServiceVersion20100801.GetResourceMetricsConfiguration");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetResourceMetricsConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetResourceMetricsConfiguration => onGraniteServiceVersion20100801GetResourceMetricsConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetResourceMetricsConfiguration, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801GetResourceMetricsConfiguration) onGraniteServiceVersion20100801GetResourceMetricsConfiguration();
        else otherwise(Value);
    }
}
