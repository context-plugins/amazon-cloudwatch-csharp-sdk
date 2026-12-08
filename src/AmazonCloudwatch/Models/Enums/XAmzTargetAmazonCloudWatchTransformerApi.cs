using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchTransformerApi>))]
public sealed class XAmzTargetAmazonCloudWatchTransformerApi : OpenStringEnum<XAmzTargetAmazonCloudWatchTransformerApi>
{
    private XAmzTargetAmazonCloudWatchTransformerApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchTransformerApi Logs20140328DeleteTransformer = new(
        "Logs_20140328.DeleteTransformer");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteTransformer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteTransformer => onLogs20140328DeleteTransformer(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteTransformer, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteTransformer) onLogs20140328DeleteTransformer();
        else otherwise(Value);
    }
}
