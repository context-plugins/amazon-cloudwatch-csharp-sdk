using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchComponentApi>))]
public sealed class XAmzTargetAmazonCloudWatchComponentApi : OpenStringEnum<XAmzTargetAmazonCloudWatchComponentApi>
{
    private XAmzTargetAmazonCloudWatchComponentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchComponentApi Ec2WindowsBarleyServiceCreateComponent = new(
        "EC2WindowsBarleyService.CreateComponent");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceCreateComponent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceCreateComponent => onEc2WindowsBarleyServiceCreateComponent(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceCreateComponent, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceCreateComponent) onEc2WindowsBarleyServiceCreateComponent();
        else otherwise(Value);
    }
}
