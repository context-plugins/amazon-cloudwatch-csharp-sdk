using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableInsightRules>))]
public sealed class XAmzTargetDisableInsightRules : OpenStringEnum<XAmzTargetDisableInsightRules>
{
    private XAmzTargetDisableInsightRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableInsightRules GraniteServiceVersion20100801DisableInsightRules = new(
        "GraniteServiceVersion20100801.DisableInsightRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DisableInsightRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DisableInsightRules => onGraniteServiceVersion20100801DisableInsightRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DisableInsightRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DisableInsightRules) onGraniteServiceVersion20100801DisableInsightRules();
        else otherwise(Value);
    }
}
