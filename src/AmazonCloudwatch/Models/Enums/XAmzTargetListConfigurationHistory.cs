using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListConfigurationHistory>))]
public sealed class XAmzTargetListConfigurationHistory : OpenStringEnum<XAmzTargetListConfigurationHistory>
{
    private XAmzTargetListConfigurationHistory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListConfigurationHistory Ec2WindowsBarleyServiceListConfigurationHistory = new(
        "EC2WindowsBarleyService.ListConfigurationHistory");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListConfigurationHistory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Ec2WindowsBarleyServiceListConfigurationHistory => onEc2WindowsBarleyServiceListConfigurationHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListConfigurationHistory, Action<string> otherwise)
    {
        if (this ==
            Ec2WindowsBarleyServiceListConfigurationHistory) onEc2WindowsBarleyServiceListConfigurationHistory();
        else otherwise(Value);
    }
}
