using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMetricStatistics>))]
public sealed class XAmzTargetGetMetricStatistics : OpenStringEnum<XAmzTargetGetMetricStatistics>
{
    private XAmzTargetGetMetricStatistics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMetricStatistics GraniteServiceVersion20100801GetMetricStatistics = new(
        "GraniteServiceVersion20100801.GetMetricStatistics");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetMetricStatistics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetMetricStatistics => onGraniteServiceVersion20100801GetMetricStatistics(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetMetricStatistics, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801GetMetricStatistics) onGraniteServiceVersion20100801GetMetricStatistics();
        else otherwise(Value);
    }
}
