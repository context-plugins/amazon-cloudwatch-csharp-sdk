using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSourcesForS3TableIntegration>))]
public sealed class XAmzTargetListSourcesForS3TableIntegration : OpenStringEnum<XAmzTargetListSourcesForS3TableIntegration>
{
    private XAmzTargetListSourcesForS3TableIntegration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSourcesForS3TableIntegration Logs20140328ListSourcesForS3TableIntegration = new(
        "Logs_20140328.ListSourcesForS3TableIntegration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListSourcesForS3TableIntegration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Logs20140328ListSourcesForS3TableIntegration => onLogs20140328ListSourcesForS3TableIntegration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListSourcesForS3TableIntegration, Action<string> otherwise)
    {
        if (this == Logs20140328ListSourcesForS3TableIntegration) onLogs20140328ListSourcesForS3TableIntegration();
        else otherwise(Value);
    }
}
