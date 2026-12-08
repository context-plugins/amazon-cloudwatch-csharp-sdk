using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWorkloads>))]
public sealed class XAmzTargetListWorkloads : OpenStringEnum<XAmzTargetListWorkloads>
{
    private XAmzTargetListWorkloads(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWorkloads Ec2WindowsBarleyServiceListWorkloads = new(
        "EC2WindowsBarleyService.ListWorkloads");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListWorkloads,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceListWorkloads => onEc2WindowsBarleyServiceListWorkloads(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListWorkloads, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceListWorkloads) onEc2WindowsBarleyServiceListWorkloads();
        else otherwise(Value);
    }
}
