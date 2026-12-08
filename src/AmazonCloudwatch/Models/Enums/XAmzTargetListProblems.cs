using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListProblems>))]
public sealed class XAmzTargetListProblems : OpenStringEnum<XAmzTargetListProblems>
{
    private XAmzTargetListProblems(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListProblems Ec2WindowsBarleyServiceListProblems = new(
        "EC2WindowsBarleyService.ListProblems");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListProblems,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceListProblems => onEc2WindowsBarleyServiceListProblems(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListProblems, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceListProblems) onEc2WindowsBarleyServiceListProblems();
        else otherwise(Value);
    }
}
