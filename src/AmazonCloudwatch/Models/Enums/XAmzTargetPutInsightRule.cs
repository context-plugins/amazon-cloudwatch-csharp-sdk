using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutInsightRule>))]
public sealed class XAmzTargetPutInsightRule : OpenStringEnum<XAmzTargetPutInsightRule>
{
    private XAmzTargetPutInsightRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutInsightRule GraniteServiceVersion20100801PutInsightRule = new(
        "GraniteServiceVersion20100801.PutInsightRule");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutInsightRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutInsightRule => onGraniteServiceVersion20100801PutInsightRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutInsightRule, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutInsightRule) onGraniteServiceVersion20100801PutInsightRule();
        else otherwise(Value);
    }
}
