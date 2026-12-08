using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagLogGroup>))]
public sealed class XAmzTargetTagLogGroup : OpenStringEnum<XAmzTargetTagLogGroup>
{
    private XAmzTargetTagLogGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagLogGroup Logs20140328TagLogGroup = new("Logs_20140328.TagLogGroup");

    public TResult Match<TResult>(Func<TResult> onLogs20140328TagLogGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328TagLogGroup => onLogs20140328TagLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328TagLogGroup, Action<string> otherwise)
    {
        if (this == Logs20140328TagLogGroup) onLogs20140328TagLogGroup();
        else otherwise(Value);
    }
}
