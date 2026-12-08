using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchIntegrationApi>))]
public sealed class XAmzTargetAmazonCloudWatchIntegrationApi : OpenStringEnum<XAmzTargetAmazonCloudWatchIntegrationApi>
{
    private XAmzTargetAmazonCloudWatchIntegrationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchIntegrationApi Logs20140328DeleteIntegration = new(
        "Logs_20140328.DeleteIntegration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteIntegration, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteIntegration => onLogs20140328DeleteIntegration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteIntegration, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteIntegration) onLogs20140328DeleteIntegration();
        else otherwise(Value);
    }
}
