using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeImportTaskBatches>))]
public sealed class XAmzTargetDescribeImportTaskBatches : OpenStringEnum<XAmzTargetDescribeImportTaskBatches>
{
    private XAmzTargetDescribeImportTaskBatches(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeImportTaskBatches Logs20140328DescribeImportTaskBatches = new(
        "Logs_20140328.DescribeImportTaskBatches");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeImportTaskBatches,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeImportTaskBatches => onLogs20140328DescribeImportTaskBatches(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeImportTaskBatches, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeImportTaskBatches) onLogs20140328DescribeImportTaskBatches();
        else otherwise(Value);
    }
}
