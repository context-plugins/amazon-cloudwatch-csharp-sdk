using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchSyslogConfigurationApi>))]
public sealed class XAmzTargetAmazonCloudWatchSyslogConfigurationApi : OpenStringEnum<XAmzTargetAmazonCloudWatchSyslogConfigurationApi>
{
    private XAmzTargetAmazonCloudWatchSyslogConfigurationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchSyslogConfigurationApi Logs20140328DeleteSyslogConfiguration = new(
        "Logs_20140328.DeleteSyslogConfiguration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteSyslogConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteSyslogConfiguration => onLogs20140328DeleteSyslogConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteSyslogConfiguration, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteSyslogConfiguration) onLogs20140328DeleteSyslogConfiguration();
        else otherwise(Value);
    }
}
