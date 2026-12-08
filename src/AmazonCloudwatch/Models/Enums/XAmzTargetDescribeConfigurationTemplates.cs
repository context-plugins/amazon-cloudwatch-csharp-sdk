using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConfigurationTemplates>))]
public sealed class XAmzTargetDescribeConfigurationTemplates : OpenStringEnum<XAmzTargetDescribeConfigurationTemplates>
{
    private XAmzTargetDescribeConfigurationTemplates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConfigurationTemplates Logs20140328DescribeConfigurationTemplates = new(
        "Logs_20140328.DescribeConfigurationTemplates");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeConfigurationTemplates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeConfigurationTemplates => onLogs20140328DescribeConfigurationTemplates(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeConfigurationTemplates, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeConfigurationTemplates) onLogs20140328DescribeConfigurationTemplates();
        else otherwise(Value);
    }
}
