using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutIntegration>))]
public sealed class XAmzTargetPutIntegration : OpenStringEnum<XAmzTargetPutIntegration>
{
    private XAmzTargetPutIntegration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutIntegration Logs20140328PutIntegration = new("Logs_20140328.PutIntegration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutIntegration, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutIntegration => onLogs20140328PutIntegration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutIntegration, Action<string> otherwise)
    {
        if (this == Logs20140328PutIntegration) onLogs20140328PutIntegration();
        else otherwise(Value);
    }
}
