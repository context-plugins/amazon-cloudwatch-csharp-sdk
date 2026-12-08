using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateResourceMetricsConfiguration>))]
public sealed class XAmzTargetUpdateResourceMetricsConfiguration : OpenStringEnum<XAmzTargetUpdateResourceMetricsConfiguration>
{
    private XAmzTargetUpdateResourceMetricsConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateResourceMetricsConfiguration GraniteServiceVersion20100801UpdateResourceMetricsConfiguration = new(
        "GraniteServiceVersion20100801.UpdateResourceMetricsConfiguration");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801UpdateResourceMetricsConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801UpdateResourceMetricsConfiguration => onGraniteServiceVersion20100801UpdateResourceMetricsConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801UpdateResourceMetricsConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801UpdateResourceMetricsConfiguration) onGraniteServiceVersion20100801UpdateResourceMetricsConfiguration();
        else otherwise(Value);
    }
}
