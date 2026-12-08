using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeImportTasks>))]
public sealed class XAmzTargetDescribeImportTasks : OpenStringEnum<XAmzTargetDescribeImportTasks>
{
    private XAmzTargetDescribeImportTasks(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeImportTasks Logs20140328DescribeImportTasks = new(
        "Logs_20140328.DescribeImportTasks");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeImportTasks, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeImportTasks => onLogs20140328DescribeImportTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeImportTasks, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeImportTasks) onLogs20140328DescribeImportTasks();
        else otherwise(Value);
    }
}
