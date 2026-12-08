using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsLogGroup>))]
public sealed class XAmzTargetListTagsLogGroup : OpenStringEnum<XAmzTargetListTagsLogGroup>
{
    private XAmzTargetListTagsLogGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsLogGroup Logs20140328ListTagsLogGroup = new(
        "Logs_20140328.ListTagsLogGroup");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListTagsLogGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListTagsLogGroup => onLogs20140328ListTagsLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListTagsLogGroup, Action<string> otherwise)
    {
        if (this == Logs20140328ListTagsLogGroup) onLogs20140328ListTagsLogGroup();
        else otherwise(Value);
    }
}
