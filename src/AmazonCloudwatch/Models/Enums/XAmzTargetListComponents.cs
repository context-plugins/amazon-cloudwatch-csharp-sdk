using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListComponents>))]
public sealed class XAmzTargetListComponents : OpenStringEnum<XAmzTargetListComponents>
{
    private XAmzTargetListComponents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListComponents Ec2WindowsBarleyServiceListComponents = new(
        "EC2WindowsBarleyService.ListComponents");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceListComponents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceListComponents => onEc2WindowsBarleyServiceListComponents(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceListComponents, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceListComponents) onEc2WindowsBarleyServiceListComponents();
        else otherwise(Value);
    }
}
