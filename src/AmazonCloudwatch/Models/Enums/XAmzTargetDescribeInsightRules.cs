using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInsightRules>))]
public sealed class XAmzTargetDescribeInsightRules : OpenStringEnum<XAmzTargetDescribeInsightRules>
{
    private XAmzTargetDescribeInsightRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInsightRules GraniteServiceVersion20100801DescribeInsightRules = new(
        "GraniteServiceVersion20100801.DescribeInsightRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DescribeInsightRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DescribeInsightRules => onGraniteServiceVersion20100801DescribeInsightRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DescribeInsightRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DescribeInsightRules) onGraniteServiceVersion20100801DescribeInsightRules();
        else otherwise(Value);
    }
}
