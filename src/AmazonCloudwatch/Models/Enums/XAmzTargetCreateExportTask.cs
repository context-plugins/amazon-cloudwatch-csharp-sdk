using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateExportTask>))]
public sealed class XAmzTargetCreateExportTask : OpenStringEnum<XAmzTargetCreateExportTask>
{
    private XAmzTargetCreateExportTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateExportTask Logs20140328CreateExportTask = new(
        "Logs_20140328.CreateExportTask");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateExportTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateExportTask => onLogs20140328CreateExportTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateExportTask, Action<string> otherwise)
    {
        if (this == Logs20140328CreateExportTask) onLogs20140328CreateExportTask();
        else otherwise(Value);
    }
}
