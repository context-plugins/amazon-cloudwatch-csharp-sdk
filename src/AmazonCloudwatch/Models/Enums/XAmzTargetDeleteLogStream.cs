using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLogStream>))]
public sealed class XAmzTargetDeleteLogStream : OpenStringEnum<XAmzTargetDeleteLogStream>
{
    private XAmzTargetDeleteLogStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLogStream Logs20140328DeleteLogStream = new("Logs_20140328.DeleteLogStream");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteLogStream, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteLogStream => onLogs20140328DeleteLogStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteLogStream, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteLogStream) onLogs20140328DeleteLogStream();
        else otherwise(Value);
    }
}
