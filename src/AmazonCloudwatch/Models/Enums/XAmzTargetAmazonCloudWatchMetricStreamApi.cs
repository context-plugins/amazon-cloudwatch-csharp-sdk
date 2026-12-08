using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchMetricStreamApi>))]
public sealed class XAmzTargetAmazonCloudWatchMetricStreamApi : OpenStringEnum<XAmzTargetAmazonCloudWatchMetricStreamApi>
{
    private XAmzTargetAmazonCloudWatchMetricStreamApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchMetricStreamApi GraniteServiceVersion20100801DeleteMetricStream = new(
        "GraniteServiceVersion20100801.DeleteMetricStream");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteMetricStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DeleteMetricStream => onGraniteServiceVersion20100801DeleteMetricStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteMetricStream, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DeleteMetricStream) onGraniteServiceVersion20100801DeleteMetricStream();
        else otherwise(Value);
    }
}
