using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateComponent>))]
public sealed class XAmzTargetUpdateComponent : OpenStringEnum<XAmzTargetUpdateComponent>
{
    private XAmzTargetUpdateComponent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateComponent Ec2WindowsBarleyServiceUpdateComponent = new(
        "EC2WindowsBarleyService.UpdateComponent");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceUpdateComponent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceUpdateComponent => onEc2WindowsBarleyServiceUpdateComponent(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceUpdateComponent, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceUpdateComponent) onEc2WindowsBarleyServiceUpdateComponent();
        else otherwise(Value);
    }
}
