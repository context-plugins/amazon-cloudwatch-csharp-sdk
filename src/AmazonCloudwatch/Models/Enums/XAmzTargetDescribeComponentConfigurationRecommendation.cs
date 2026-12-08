using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeComponentConfigurationRecommendation>))]
public sealed class XAmzTargetDescribeComponentConfigurationRecommendation : OpenStringEnum<XAmzTargetDescribeComponentConfigurationRecommendation>
{
    private XAmzTargetDescribeComponentConfigurationRecommendation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeComponentConfigurationRecommendation Ec2WindowsBarleyServiceDescribeComponentConfigurationRecommendation = new(
        "EC2WindowsBarleyService.DescribeComponentConfigurationRecommendation");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeComponentConfigurationRecommendation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Ec2WindowsBarleyServiceDescribeComponentConfigurationRecommendation => onEc2WindowsBarleyServiceDescribeComponentConfigurationRecommendation(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeComponentConfigurationRecommendation,
        Action<string> otherwise)
    {
        if (this ==
            Ec2WindowsBarleyServiceDescribeComponentConfigurationRecommendation) onEc2WindowsBarleyServiceDescribeComponentConfigurationRecommendation();
        else otherwise(Value);
    }
}
