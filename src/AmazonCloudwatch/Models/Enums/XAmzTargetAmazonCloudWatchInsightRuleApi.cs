using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchInsightRuleApi>))]
public sealed class XAmzTargetAmazonCloudWatchInsightRuleApi : OpenStringEnum<XAmzTargetAmazonCloudWatchInsightRuleApi>
{
    private XAmzTargetAmazonCloudWatchInsightRuleApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchInsightRuleApi GraniteServiceVersion20100801DeleteInsightRules = new(
        "GraniteServiceVersion20100801.DeleteInsightRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteInsightRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DeleteInsightRules => onGraniteServiceVersion20100801DeleteInsightRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteInsightRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DeleteInsightRules) onGraniteServiceVersion20100801DeleteInsightRules();
        else otherwise(Value);
    }
}
