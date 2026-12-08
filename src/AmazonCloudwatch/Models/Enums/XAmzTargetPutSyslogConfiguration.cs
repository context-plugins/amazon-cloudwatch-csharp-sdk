using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutSyslogConfiguration>))]
public sealed class XAmzTargetPutSyslogConfiguration : OpenStringEnum<XAmzTargetPutSyslogConfiguration>
{
    private XAmzTargetPutSyslogConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutSyslogConfiguration Logs20140328PutSyslogConfiguration = new(
        "Logs_20140328.PutSyslogConfiguration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutSyslogConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutSyslogConfiguration => onLogs20140328PutSyslogConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutSyslogConfiguration, Action<string> otherwise)
    {
        if (this == Logs20140328PutSyslogConfiguration) onLogs20140328PutSyslogConfiguration();
        else otherwise(Value);
    }
}
