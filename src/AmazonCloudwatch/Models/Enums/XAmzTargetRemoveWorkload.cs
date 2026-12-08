using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveWorkload>))]
public sealed class XAmzTargetRemoveWorkload : OpenStringEnum<XAmzTargetRemoveWorkload>
{
    private XAmzTargetRemoveWorkload(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveWorkload Ec2WindowsBarleyServiceRemoveWorkload = new(
        "EC2WindowsBarleyService.RemoveWorkload");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceRemoveWorkload,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceRemoveWorkload => onEc2WindowsBarleyServiceRemoveWorkload(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceRemoveWorkload, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceRemoveWorkload) onEc2WindowsBarleyServiceRemoveWorkload();
        else otherwise(Value);
    }
}
