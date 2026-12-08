using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchSourceApi>))]
public sealed class XAmzTargetAmazonCloudWatchSourceApi : OpenStringEnum<XAmzTargetAmazonCloudWatchSourceApi>
{
    private XAmzTargetAmazonCloudWatchSourceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchSourceApi Logs20140328AssociateSourceToS3TableIntegration = new(
        "Logs_20140328.AssociateSourceToS3TableIntegration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328AssociateSourceToS3TableIntegration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Logs20140328AssociateSourceToS3TableIntegration => onLogs20140328AssociateSourceToS3TableIntegration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328AssociateSourceToS3TableIntegration, Action<string> otherwise)
    {
        if (this ==
            Logs20140328AssociateSourceToS3TableIntegration) onLogs20140328AssociateSourceToS3TableIntegration();
        else otherwise(Value);
    }
}
