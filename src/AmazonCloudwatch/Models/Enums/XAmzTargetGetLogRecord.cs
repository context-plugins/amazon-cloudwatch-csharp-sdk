using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogRecord>))]
public sealed class XAmzTargetGetLogRecord : OpenStringEnum<XAmzTargetGetLogRecord>
{
    private XAmzTargetGetLogRecord(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogRecord Logs20140328GetLogRecord = new("Logs_20140328.GetLogRecord");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLogRecord, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLogRecord => onLogs20140328GetLogRecord(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLogRecord, Action<string> otherwise)
    {
        if (this == Logs20140328GetLogRecord) onLogs20140328GetLogRecord();
        else otherwise(Value);
    }
}
