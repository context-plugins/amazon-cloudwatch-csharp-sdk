using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeComponent>))]
public sealed class XAmzTargetDescribeComponent : OpenStringEnum<XAmzTargetDescribeComponent>
{
    private XAmzTargetDescribeComponent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeComponent Ec2WindowsBarleyServiceDescribeComponent = new(
        "EC2WindowsBarleyService.DescribeComponent");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeComponent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDescribeComponent => onEc2WindowsBarleyServiceDescribeComponent(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeComponent, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDescribeComponent) onEc2WindowsBarleyServiceDescribeComponent();
        else otherwise(Value);
    }
}
