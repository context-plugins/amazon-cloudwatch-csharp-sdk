using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateProblem>))]
public sealed class XAmzTargetUpdateProblem : OpenStringEnum<XAmzTargetUpdateProblem>
{
    private XAmzTargetUpdateProblem(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateProblem Ec2WindowsBarleyServiceUpdateProblem = new(
        "EC2WindowsBarleyService.UpdateProblem");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceUpdateProblem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceUpdateProblem => onEc2WindowsBarleyServiceUpdateProblem(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceUpdateProblem, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceUpdateProblem) onEc2WindowsBarleyServiceUpdateProblem();
        else otherwise(Value);
    }
}
