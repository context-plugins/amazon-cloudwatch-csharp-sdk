using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchWorkloadApi>))]
public sealed class XAmzTargetAmazonCloudWatchWorkloadApi : OpenStringEnum<XAmzTargetAmazonCloudWatchWorkloadApi>
{
    private XAmzTargetAmazonCloudWatchWorkloadApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchWorkloadApi Ec2WindowsBarleyServiceAddWorkload = new(
        "EC2WindowsBarleyService.AddWorkload");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceAddWorkload,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceAddWorkload => onEc2WindowsBarleyServiceAddWorkload(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceAddWorkload, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceAddWorkload) onEc2WindowsBarleyServiceAddWorkload();
        else otherwise(Value);
    }
}
