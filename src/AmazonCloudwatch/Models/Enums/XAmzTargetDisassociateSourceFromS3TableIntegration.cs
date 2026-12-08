using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateSourceFromS3TableIntegration>))]
public sealed class XAmzTargetDisassociateSourceFromS3TableIntegration : OpenStringEnum<XAmzTargetDisassociateSourceFromS3TableIntegration>
{
    private XAmzTargetDisassociateSourceFromS3TableIntegration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateSourceFromS3TableIntegration Logs20140328DisassociateSourceFromS3TableIntegration = new(
        "Logs_20140328.DisassociateSourceFromS3TableIntegration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DisassociateSourceFromS3TableIntegration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Logs20140328DisassociateSourceFromS3TableIntegration => onLogs20140328DisassociateSourceFromS3TableIntegration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DisassociateSourceFromS3TableIntegration, Action<string> otherwise)
    {
        if (this ==
            Logs20140328DisassociateSourceFromS3TableIntegration) onLogs20140328DisassociateSourceFromS3TableIntegration();
        else otherwise(Value);
    }
}
