using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAlarmContributors>))]
public sealed class XAmzTargetDescribeAlarmContributors : OpenStringEnum<XAmzTargetDescribeAlarmContributors>
{
    private XAmzTargetDescribeAlarmContributors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAlarmContributors GraniteServiceVersion20100801DescribeAlarmContributors = new(
        "GraniteServiceVersion20100801.DescribeAlarmContributors");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DescribeAlarmContributors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DescribeAlarmContributors => onGraniteServiceVersion20100801DescribeAlarmContributors(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DescribeAlarmContributors, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DescribeAlarmContributors) onGraniteServiceVersion20100801DescribeAlarmContributors();
        else otherwise(Value);
    }
}
