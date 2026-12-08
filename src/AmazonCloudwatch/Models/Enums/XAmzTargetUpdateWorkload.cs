using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateWorkload>))]
public sealed class XAmzTargetUpdateWorkload : OpenStringEnum<XAmzTargetUpdateWorkload>
{
    private XAmzTargetUpdateWorkload(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateWorkload Ec2WindowsBarleyServiceUpdateWorkload = new(
        "EC2WindowsBarleyService.UpdateWorkload");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceUpdateWorkload,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceUpdateWorkload => onEc2WindowsBarleyServiceUpdateWorkload(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceUpdateWorkload, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceUpdateWorkload) onEc2WindowsBarleyServiceUpdateWorkload();
        else otherwise(Value);
    }
}
