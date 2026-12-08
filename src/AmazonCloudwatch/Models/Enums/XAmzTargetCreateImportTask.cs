using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateImportTask>))]
public sealed class XAmzTargetCreateImportTask : OpenStringEnum<XAmzTargetCreateImportTask>
{
    private XAmzTargetCreateImportTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateImportTask Logs20140328CreateImportTask = new(
        "Logs_20140328.CreateImportTask");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateImportTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateImportTask => onLogs20140328CreateImportTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateImportTask, Action<string> otherwise)
    {
        if (this == Logs20140328CreateImportTask) onLogs20140328CreateImportTask();
        else otherwise(Value);
    }
}
