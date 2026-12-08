using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIntegrations>))]
public sealed class XAmzTargetListIntegrations : OpenStringEnum<XAmzTargetListIntegrations>
{
    private XAmzTargetListIntegrations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIntegrations Logs20140328ListIntegrations = new(
        "Logs_20140328.ListIntegrations");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListIntegrations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListIntegrations => onLogs20140328ListIntegrations(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListIntegrations, Action<string> otherwise)
    {
        if (this == Logs20140328ListIntegrations) onLogs20140328ListIntegrations();
        else otherwise(Value);
    }
}
