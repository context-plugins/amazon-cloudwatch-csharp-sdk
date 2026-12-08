using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplication>))]
public sealed class XAmzTargetDeleteApplication : OpenStringEnum<XAmzTargetDeleteApplication>
{
    private XAmzTargetDeleteApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplication Ec2WindowsBarleyServiceDeleteApplication = new(
        "EC2WindowsBarleyService.DeleteApplication");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDeleteApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDeleteApplication => onEc2WindowsBarleyServiceDeleteApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDeleteApplication, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDeleteApplication) onEc2WindowsBarleyServiceDeleteApplication();
        else otherwise(Value);
    }
}
