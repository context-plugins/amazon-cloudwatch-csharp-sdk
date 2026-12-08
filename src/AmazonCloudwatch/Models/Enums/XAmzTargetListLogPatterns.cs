using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLogPatterns>))]
public sealed class XAmzTargetListLogPatterns : OpenStringEnum<XAmzTargetListLogPatterns>
{
    private XAmzTargetListLogPatterns(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLogPatterns Ec2WindowsBarleyServiceListLogPatterns = new(
        "EC2WindowsBarleyService.ListLogPatterns");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListLogPatterns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceListLogPatterns => onEc2WindowsBarleyServiceListLogPatterns(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListLogPatterns, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceListLogPatterns) onEc2WindowsBarleyServiceListLogPatterns();
        else otherwise(Value);
    }
}
