using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLogGroup>))]
public sealed class XAmzTargetDeleteLogGroup : OpenStringEnum<XAmzTargetDeleteLogGroup>
{
    private XAmzTargetDeleteLogGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLogGroup Logs20140328DeleteLogGroup = new("Logs_20140328.DeleteLogGroup");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteLogGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteLogGroup => onLogs20140328DeleteLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteLogGroup, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteLogGroup) onLogs20140328DeleteLogGroup();
        else otherwise(Value);
    }
}
