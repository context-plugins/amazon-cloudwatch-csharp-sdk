using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplication>))]
public sealed class XAmzTargetDescribeApplication : OpenStringEnum<XAmzTargetDescribeApplication>
{
    private XAmzTargetDescribeApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplication Ec2WindowsBarleyServiceDescribeApplication = new(
        "EC2WindowsBarleyService.DescribeApplication");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDescribeApplication => onEc2WindowsBarleyServiceDescribeApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeApplication, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDescribeApplication) onEc2WindowsBarleyServiceDescribeApplication();
        else otherwise(Value);
    }
}
