using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeComponentConfiguration>))]
public sealed class XAmzTargetDescribeComponentConfiguration : OpenStringEnum<XAmzTargetDescribeComponentConfiguration>
{
    private XAmzTargetDescribeComponentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeComponentConfiguration Ec2WindowsBarleyServiceDescribeComponentConfiguration = new(
        "EC2WindowsBarleyService.DescribeComponentConfiguration");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeComponentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Ec2WindowsBarleyServiceDescribeComponentConfiguration => onEc2WindowsBarleyServiceDescribeComponentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeComponentConfiguration, Action<string> otherwise)
    {
        if (this ==
            Ec2WindowsBarleyServiceDescribeComponentConfiguration) onEc2WindowsBarleyServiceDescribeComponentConfiguration();
        else otherwise(Value);
    }
}
