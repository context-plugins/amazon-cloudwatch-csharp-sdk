using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLogPattern>))]
public sealed class XAmzTargetUpdateLogPattern : OpenStringEnum<XAmzTargetUpdateLogPattern>
{
    private XAmzTargetUpdateLogPattern(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLogPattern Ec2WindowsBarleyServiceUpdateLogPattern = new(
        "EC2WindowsBarleyService.UpdateLogPattern");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceUpdateLogPattern,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceUpdateLogPattern => onEc2WindowsBarleyServiceUpdateLogPattern(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceUpdateLogPattern, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceUpdateLogPattern) onEc2WindowsBarleyServiceUpdateLogPattern();
        else otherwise(Value);
    }
}
