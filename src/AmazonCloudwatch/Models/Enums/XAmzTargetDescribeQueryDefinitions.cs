using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeQueryDefinitions>))]
public sealed class XAmzTargetDescribeQueryDefinitions : OpenStringEnum<XAmzTargetDescribeQueryDefinitions>
{
    private XAmzTargetDescribeQueryDefinitions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeQueryDefinitions Logs20140328DescribeQueryDefinitions = new(
        "Logs_20140328.DescribeQueryDefinitions");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeQueryDefinitions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeQueryDefinitions => onLogs20140328DescribeQueryDefinitions(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeQueryDefinitions, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeQueryDefinitions) onLogs20140328DescribeQueryDefinitions();
        else otherwise(Value);
    }
}
