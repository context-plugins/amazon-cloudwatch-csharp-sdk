using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchProblemApi>))]
public sealed class XAmzTargetAmazonCloudWatchProblemApi : OpenStringEnum<XAmzTargetAmazonCloudWatchProblemApi>
{
    private XAmzTargetAmazonCloudWatchProblemApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchProblemApi Ec2WindowsBarleyServiceDescribeProblem = new(
        "EC2WindowsBarleyService.DescribeProblem");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeProblem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDescribeProblem => onEc2WindowsBarleyServiceDescribeProblem(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeProblem, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDescribeProblem) onEc2WindowsBarleyServiceDescribeProblem();
        else otherwise(Value);
    }
}
