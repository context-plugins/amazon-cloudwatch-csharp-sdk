using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogGroupFields>))]
public sealed class XAmzTargetGetLogGroupFields : OpenStringEnum<XAmzTargetGetLogGroupFields>
{
    private XAmzTargetGetLogGroupFields(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogGroupFields Logs20140328GetLogGroupFields = new(
        "Logs_20140328.GetLogGroupFields");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLogGroupFields, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLogGroupFields => onLogs20140328GetLogGroupFields(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLogGroupFields, Action<string> otherwise)
    {
        if (this == Logs20140328GetLogGroupFields) onLogs20140328GetLogGroupFields();
        else otherwise(Value);
    }
}
