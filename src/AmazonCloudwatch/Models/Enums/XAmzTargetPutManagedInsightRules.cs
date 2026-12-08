using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutManagedInsightRules>))]
public sealed class XAmzTargetPutManagedInsightRules : OpenStringEnum<XAmzTargetPutManagedInsightRules>
{
    private XAmzTargetPutManagedInsightRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutManagedInsightRules GraniteServiceVersion20100801PutManagedInsightRules = new(
        "GraniteServiceVersion20100801.PutManagedInsightRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutManagedInsightRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutManagedInsightRules => onGraniteServiceVersion20100801PutManagedInsightRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutManagedInsightRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801PutManagedInsightRules) onGraniteServiceVersion20100801PutManagedInsightRules();
        else otherwise(Value);
    }
}
