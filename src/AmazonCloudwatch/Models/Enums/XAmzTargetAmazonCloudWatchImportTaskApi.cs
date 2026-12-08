using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchImportTaskApi>))]
public sealed class XAmzTargetAmazonCloudWatchImportTaskApi : OpenStringEnum<XAmzTargetAmazonCloudWatchImportTaskApi>
{
    private XAmzTargetAmazonCloudWatchImportTaskApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchImportTaskApi Logs20140328CancelImportTask = new(
        "Logs_20140328.CancelImportTask");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CancelImportTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CancelImportTask => onLogs20140328CancelImportTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CancelImportTask, Action<string> otherwise)
    {
        if (this == Logs20140328CancelImportTask) onLogs20140328CancelImportTask();
        else otherwise(Value);
    }
}
