using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchLogPatternApi>))]
public sealed class XAmzTargetAmazonCloudWatchLogPatternApi : OpenStringEnum<XAmzTargetAmazonCloudWatchLogPatternApi>
{
    private XAmzTargetAmazonCloudWatchLogPatternApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchLogPatternApi Ec2WindowsBarleyServiceCreateLogPattern = new(
        "EC2WindowsBarleyService.CreateLogPattern");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceCreateLogPattern,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceCreateLogPattern => onEc2WindowsBarleyServiceCreateLogPattern(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceCreateLogPattern, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceCreateLogPattern) onEc2WindowsBarleyServiceCreateLogPattern();
        else otherwise(Value);
    }
}
