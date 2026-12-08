using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchQueryDefinitionApi>))]
public sealed class XAmzTargetAmazonCloudWatchQueryDefinitionApi : OpenStringEnum<XAmzTargetAmazonCloudWatchQueryDefinitionApi>
{
    private XAmzTargetAmazonCloudWatchQueryDefinitionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchQueryDefinitionApi Logs20140328DeleteQueryDefinition = new(
        "Logs_20140328.DeleteQueryDefinition");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteQueryDefinition, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteQueryDefinition => onLogs20140328DeleteQueryDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteQueryDefinition, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteQueryDefinition) onLogs20140328DeleteQueryDefinition();
        else otherwise(Value);
    }
}
