using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplications>))]
public sealed class XAmzTargetListApplications : OpenStringEnum<XAmzTargetListApplications>
{
    private XAmzTargetListApplications(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplications Ec2WindowsBarleyServiceListApplications = new(
        "EC2WindowsBarleyService.ListApplications");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListApplications,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceListApplications => onEc2WindowsBarleyServiceListApplications(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListApplications, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceListApplications) onEc2WindowsBarleyServiceListApplications();
        else otherwise(Value);
    }
}
