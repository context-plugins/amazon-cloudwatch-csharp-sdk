using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableInsightRules>))]
public sealed class XAmzTargetEnableInsightRules : OpenStringEnum<XAmzTargetEnableInsightRules>
{
    private XAmzTargetEnableInsightRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableInsightRules GraniteServiceVersion20100801EnableInsightRules = new(
        "GraniteServiceVersion20100801.EnableInsightRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801EnableInsightRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801EnableInsightRules => onGraniteServiceVersion20100801EnableInsightRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801EnableInsightRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801EnableInsightRules) onGraniteServiceVersion20100801EnableInsightRules();
        else otherwise(Value);
    }
}
