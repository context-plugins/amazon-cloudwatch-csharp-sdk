using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLogPattern>))]
public sealed class XAmzTargetDescribeLogPattern : OpenStringEnum<XAmzTargetDescribeLogPattern>
{
    private XAmzTargetDescribeLogPattern(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLogPattern Ec2WindowsBarleyServiceDescribeLogPattern = new(
        "EC2WindowsBarleyService.DescribeLogPattern");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeLogPattern,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDescribeLogPattern => onEc2WindowsBarleyServiceDescribeLogPattern(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeLogPattern, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDescribeLogPattern) onEc2WindowsBarleyServiceDescribeLogPattern();
        else otherwise(Value);
    }
}
