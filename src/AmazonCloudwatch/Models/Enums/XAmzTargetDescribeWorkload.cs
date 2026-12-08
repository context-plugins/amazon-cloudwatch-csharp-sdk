using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeWorkload>))]
public sealed class XAmzTargetDescribeWorkload : OpenStringEnum<XAmzTargetDescribeWorkload>
{
    private XAmzTargetDescribeWorkload(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeWorkload Ec2WindowsBarleyServiceDescribeWorkload = new(
        "EC2WindowsBarleyService.DescribeWorkload");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeWorkload,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDescribeWorkload => onEc2WindowsBarleyServiceDescribeWorkload(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeWorkload, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDescribeWorkload) onEc2WindowsBarleyServiceDescribeWorkload();
        else otherwise(Value);
    }
}
