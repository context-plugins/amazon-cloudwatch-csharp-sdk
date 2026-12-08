using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAnomalyDetector>))]
public sealed class XAmzTargetPutAnomalyDetector : OpenStringEnum<XAmzTargetPutAnomalyDetector>
{
    private XAmzTargetPutAnomalyDetector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAnomalyDetector GraniteServiceVersion20100801PutAnomalyDetector = new(
        "GraniteServiceVersion20100801.PutAnomalyDetector");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutAnomalyDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutAnomalyDetector => onGraniteServiceVersion20100801PutAnomalyDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutAnomalyDetector, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801PutAnomalyDetector) onGraniteServiceVersion20100801PutAnomalyDetector();
        else otherwise(Value);
    }
}
