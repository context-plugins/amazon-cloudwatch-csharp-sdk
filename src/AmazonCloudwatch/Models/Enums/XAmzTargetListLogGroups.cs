using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLogGroups>))]
public sealed class XAmzTargetListLogGroups : OpenStringEnum<XAmzTargetListLogGroups>
{
    private XAmzTargetListLogGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLogGroups Logs20140328ListLogGroups = new("Logs_20140328.ListLogGroups");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListLogGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListLogGroups => onLogs20140328ListLogGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListLogGroups, Action<string> otherwise)
    {
        if (this == Logs20140328ListLogGroups) onLogs20140328ListLogGroups();
        else otherwise(Value);
    }
}
