using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchApplicationApi>))]
public sealed class XAmzTargetAmazonCloudWatchApplicationApi : OpenStringEnum<XAmzTargetAmazonCloudWatchApplicationApi>
{
    private XAmzTargetAmazonCloudWatchApplicationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchApplicationApi Ec2WindowsBarleyServiceCreateApplication = new(
        "EC2WindowsBarleyService.CreateApplication");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceCreateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceCreateApplication => onEc2WindowsBarleyServiceCreateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceCreateApplication, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceCreateApplication) onEc2WindowsBarleyServiceCreateApplication();
        else otherwise(Value);
    }
}
