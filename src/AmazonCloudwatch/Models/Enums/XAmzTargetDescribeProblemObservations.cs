using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeProblemObservations>))]
public sealed class XAmzTargetDescribeProblemObservations : OpenStringEnum<XAmzTargetDescribeProblemObservations>
{
    private XAmzTargetDescribeProblemObservations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeProblemObservations Ec2WindowsBarleyServiceDescribeProblemObservations = new(
        "EC2WindowsBarleyService.DescribeProblemObservations");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDescribeProblemObservations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Ec2WindowsBarleyServiceDescribeProblemObservations => onEc2WindowsBarleyServiceDescribeProblemObservations(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDescribeProblemObservations, Action<string> otherwise)
    {
        if (this ==
            Ec2WindowsBarleyServiceDescribeProblemObservations) onEc2WindowsBarleyServiceDescribeProblemObservations();
        else otherwise(Value);
    }
}
