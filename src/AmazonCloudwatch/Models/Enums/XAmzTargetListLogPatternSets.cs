using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLogPatternSets>))]
public sealed class XAmzTargetListLogPatternSets : OpenStringEnum<XAmzTargetListLogPatternSets>
{
    private XAmzTargetListLogPatternSets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLogPatternSets Ec2WindowsBarleyServiceListLogPatternSets = new(
        "EC2WindowsBarleyService.ListLogPatternSets");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListLogPatternSets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceListLogPatternSets => onEc2WindowsBarleyServiceListLogPatternSets(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListLogPatternSets, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceListLogPatternSets) onEc2WindowsBarleyServiceListLogPatternSets();
        else otherwise(Value);
    }
}
