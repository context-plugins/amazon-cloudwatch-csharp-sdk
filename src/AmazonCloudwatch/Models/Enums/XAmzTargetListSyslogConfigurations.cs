using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSyslogConfigurations>))]
public sealed class XAmzTargetListSyslogConfigurations : OpenStringEnum<XAmzTargetListSyslogConfigurations>
{
    private XAmzTargetListSyslogConfigurations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSyslogConfigurations Logs20140328ListSyslogConfigurations = new(
        "Logs_20140328.ListSyslogConfigurations");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListSyslogConfigurations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListSyslogConfigurations => onLogs20140328ListSyslogConfigurations(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListSyslogConfigurations, Action<string> otherwise)
    {
        if (this == Logs20140328ListSyslogConfigurations) onLogs20140328ListSyslogConfigurations();
        else otherwise(Value);
    }
}
