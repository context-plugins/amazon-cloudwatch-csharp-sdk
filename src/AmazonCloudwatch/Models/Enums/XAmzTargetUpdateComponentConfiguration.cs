using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateComponentConfiguration>))]
public sealed class XAmzTargetUpdateComponentConfiguration : OpenStringEnum<XAmzTargetUpdateComponentConfiguration>
{
    private XAmzTargetUpdateComponentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateComponentConfiguration Ec2WindowsBarleyServiceUpdateComponentConfiguration = new(
        "EC2WindowsBarleyService.UpdateComponentConfiguration");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceUpdateComponentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Ec2WindowsBarleyServiceUpdateComponentConfiguration => onEc2WindowsBarleyServiceUpdateComponentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceUpdateComponentConfiguration, Action<string> otherwise)
    {
        if (this ==
            Ec2WindowsBarleyServiceUpdateComponentConfiguration) onEc2WindowsBarleyServiceUpdateComponentConfiguration();
        else otherwise(Value);
    }
}
