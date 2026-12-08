using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogObject>))]
public sealed class XAmzTargetGetLogObject : OpenStringEnum<XAmzTargetGetLogObject>
{
    private XAmzTargetGetLogObject(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogObject Logs20140328GetLogObject = new("Logs_20140328.GetLogObject");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLogObject, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLogObject => onLogs20140328GetLogObject(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLogObject, Action<string> otherwise)
    {
        if (this == Logs20140328GetLogObject) onLogs20140328GetLogObject();
        else otherwise(Value);
    }
}
