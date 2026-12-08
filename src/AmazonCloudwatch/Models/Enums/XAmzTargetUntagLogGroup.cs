using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagLogGroup>))]
public sealed class XAmzTargetUntagLogGroup : OpenStringEnum<XAmzTargetUntagLogGroup>
{
    private XAmzTargetUntagLogGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagLogGroup Logs20140328UntagLogGroup = new("Logs_20140328.UntagLogGroup");

    public TResult Match<TResult>(Func<TResult> onLogs20140328UntagLogGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328UntagLogGroup => onLogs20140328UntagLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328UntagLogGroup, Action<string> otherwise)
    {
        if (this == Logs20140328UntagLogGroup) onLogs20140328UntagLogGroup();
        else otherwise(Value);
    }
}
