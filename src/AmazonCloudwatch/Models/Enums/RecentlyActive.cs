using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// To filter the results to show only metrics that have had data points published in the past three hours, specify this parameter with a value of PT3H. This is the only valid value for this parameter. The results that are returned are an approximation of the value you specify. There is a low probability that the returned results include metrics with last published data as much as 50 minutes more than the specified time interval.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecentlyActive>))]
public sealed class RecentlyActive : OpenStringEnum<RecentlyActive>
{
    private RecentlyActive(string value) : base(value)
    {
    }

    public static readonly RecentlyActive Pt3H = new("PT3H");

    public TResult Match<TResult>(Func<TResult> onPt3H, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pt3H => onPt3H(),
            _ => otherwise(Value)
        };

    public void Match(Action onPt3H, Action<string> otherwise)
    {
        if (this == Pt3H) onPt3H();
        else otherwise(Value);
    }
}
