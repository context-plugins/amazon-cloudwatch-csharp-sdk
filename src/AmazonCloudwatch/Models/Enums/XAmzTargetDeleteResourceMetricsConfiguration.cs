using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResourceMetricsConfiguration>))]
public sealed class XAmzTargetDeleteResourceMetricsConfiguration : OpenStringEnum<XAmzTargetDeleteResourceMetricsConfiguration>
{
    private XAmzTargetDeleteResourceMetricsConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResourceMetricsConfiguration GraniteServiceVersion20100801DeleteResourceMetricsConfiguration = new(
        "GraniteServiceVersion20100801.DeleteResourceMetricsConfiguration");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteResourceMetricsConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DeleteResourceMetricsConfiguration => onGraniteServiceVersion20100801DeleteResourceMetricsConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteResourceMetricsConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DeleteResourceMetricsConfiguration) onGraniteServiceVersion20100801DeleteResourceMetricsConfiguration();
        else otherwise(Value);
    }
}
