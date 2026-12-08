using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeObservation>))]
public sealed class XAmzTargetDescribeObservation : OpenStringEnum<XAmzTargetDescribeObservation>
{
    private XAmzTargetDescribeObservation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeObservation Ec2WindowsBarleyServiceDescribeObservation = new(
        "EC2WindowsBarleyService.DescribeObservation");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeObservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDescribeObservation => onEc2WindowsBarleyServiceDescribeObservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeObservation, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDescribeObservation) onEc2WindowsBarleyServiceDescribeObservation();
        else otherwise(Value);
    }
}
