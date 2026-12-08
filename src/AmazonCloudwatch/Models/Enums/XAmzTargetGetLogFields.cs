using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogFields>))]
public sealed class XAmzTargetGetLogFields : OpenStringEnum<XAmzTargetGetLogFields>
{
    private XAmzTargetGetLogFields(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogFields Logs20140328GetLogFields = new("Logs_20140328.GetLogFields");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLogFields, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLogFields => onLogs20140328GetLogFields(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLogFields, Action<string> otherwise)
    {
        if (this == Logs20140328GetLogFields) onLogs20140328GetLogFields();
        else otherwise(Value);
    }
}
