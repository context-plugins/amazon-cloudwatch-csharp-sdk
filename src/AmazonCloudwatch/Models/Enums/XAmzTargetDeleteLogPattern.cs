using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLogPattern>))]
public sealed class XAmzTargetDeleteLogPattern : OpenStringEnum<XAmzTargetDeleteLogPattern>
{
    private XAmzTargetDeleteLogPattern(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLogPattern Ec2WindowsBarleyServiceDeleteLogPattern = new(
        "EC2WindowsBarleyService.DeleteLogPattern");

    public TResult Match<TResult>(Func<TResult> onEc2WindowsBarleyServiceDeleteLogPattern,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2WindowsBarleyServiceDeleteLogPattern => onEc2WindowsBarleyServiceDeleteLogPattern(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2WindowsBarleyServiceDeleteLogPattern, Action<string> otherwise)
    {
        if (this == Ec2WindowsBarleyServiceDeleteLogPattern) onEc2WindowsBarleyServiceDeleteLogPattern();
        else otherwise(Value);
    }
}
