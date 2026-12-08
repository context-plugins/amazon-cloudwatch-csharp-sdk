using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApplication>))]
public sealed class XAmzTargetUpdateApplication : OpenStringEnum<XAmzTargetUpdateApplication>
{
    private XAmzTargetUpdateApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApplication Ec2WindowsBarleyServiceUpdateApplication = new(
        "EC2WindowsBarleyService.UpdateApplication");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceUpdateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceUpdateApplication => onEc2WindowsBarleyServiceUpdateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceUpdateApplication, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceUpdateApplication) onEc2WindowsBarleyServiceUpdateApplication();
        else otherwise(Value);
    }
}
