using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListManagedInsightRules>))]
public sealed class XAmzTargetListManagedInsightRules : OpenStringEnum<XAmzTargetListManagedInsightRules>
{
    private XAmzTargetListManagedInsightRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListManagedInsightRules GraniteServiceVersion20100801ListManagedInsightRules = new(
        "GraniteServiceVersion20100801.ListManagedInsightRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801ListManagedInsightRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801ListManagedInsightRules => onGraniteServiceVersion20100801ListManagedInsightRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801ListManagedInsightRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801ListManagedInsightRules) onGraniteServiceVersion20100801ListManagedInsightRules();
        else otherwise(Value);
    }
}
