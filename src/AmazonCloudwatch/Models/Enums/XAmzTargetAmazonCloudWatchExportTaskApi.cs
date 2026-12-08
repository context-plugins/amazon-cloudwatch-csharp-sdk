using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchExportTaskApi>))]
public sealed class XAmzTargetAmazonCloudWatchExportTaskApi : OpenStringEnum<XAmzTargetAmazonCloudWatchExportTaskApi>
{
    private XAmzTargetAmazonCloudWatchExportTaskApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchExportTaskApi Logs20140328CancelExportTask = new(
        "Logs_20140328.CancelExportTask");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CancelExportTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CancelExportTask => onLogs20140328CancelExportTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CancelExportTask, Action<string> otherwise)
    {
        if (this == Logs20140328CancelExportTask) onLogs20140328CancelExportTask();
        else otherwise(Value);
    }
}
