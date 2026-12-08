using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchAnomalyDetectorApi>))]
public sealed class XAmzTargetAmazonCloudWatchAnomalyDetectorApi : OpenStringEnum<XAmzTargetAmazonCloudWatchAnomalyDetectorApi>
{
    private XAmzTargetAmazonCloudWatchAnomalyDetectorApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchAnomalyDetectorApi GraniteServiceVersion20100801DeleteAnomalyDetector = new(
        "GraniteServiceVersion20100801.DeleteAnomalyDetector");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteAnomalyDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DeleteAnomalyDetector => onGraniteServiceVersion20100801DeleteAnomalyDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteAnomalyDetector, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DeleteAnomalyDetector) onGraniteServiceVersion20100801DeleteAnomalyDetector();
        else otherwise(Value);
    }
}
