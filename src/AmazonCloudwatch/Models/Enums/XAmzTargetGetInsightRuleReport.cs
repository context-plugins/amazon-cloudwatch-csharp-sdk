using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetInsightRuleReport>))]
public sealed class XAmzTargetGetInsightRuleReport : OpenStringEnum<XAmzTargetGetInsightRuleReport>
{
    private XAmzTargetGetInsightRuleReport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetInsightRuleReport GraniteServiceVersion20100801GetInsightRuleReport = new(
        "GraniteServiceVersion20100801.GetInsightRuleReport");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetInsightRuleReport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetInsightRuleReport => onGraniteServiceVersion20100801GetInsightRuleReport(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetInsightRuleReport, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801GetInsightRuleReport) onGraniteServiceVersion20100801GetInsightRuleReport();
        else otherwise(Value);
    }
}
