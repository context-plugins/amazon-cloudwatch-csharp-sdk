using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteComponent>))]
public sealed class XAmzTargetDeleteComponent : OpenStringEnum<XAmzTargetDeleteComponent>
{
    private XAmzTargetDeleteComponent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteComponent Ec2WindowsBarleyServiceDeleteComponent = new(
        "EC2WindowsBarleyService.DeleteComponent");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDeleteComponent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDeleteComponent => onEc2WindowsBarleyServiceDeleteComponent(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDeleteComponent, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDeleteComponent) onEc2WindowsBarleyServiceDeleteComponent();
        else otherwise(Value);
    }
}
