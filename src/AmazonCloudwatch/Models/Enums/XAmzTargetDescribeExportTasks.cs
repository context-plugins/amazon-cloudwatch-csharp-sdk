using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExportTasks>))]
public sealed class XAmzTargetDescribeExportTasks : OpenStringEnum<XAmzTargetDescribeExportTasks>
{
    private XAmzTargetDescribeExportTasks(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExportTasks Logs20140328DescribeExportTasks = new(
        "Logs_20140328.DescribeExportTasks");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeExportTasks, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeExportTasks => onLogs20140328DescribeExportTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeExportTasks, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeExportTasks) onLogs20140328DescribeExportTasks();
        else otherwise(Value);
    }
}
