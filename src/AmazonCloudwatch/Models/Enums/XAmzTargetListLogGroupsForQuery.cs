using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLogGroupsForQuery>))]
public sealed class XAmzTargetListLogGroupsForQuery : OpenStringEnum<XAmzTargetListLogGroupsForQuery>
{
    private XAmzTargetListLogGroupsForQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLogGroupsForQuery Logs20140328ListLogGroupsForQuery = new(
        "Logs_20140328.ListLogGroupsForQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListLogGroupsForQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListLogGroupsForQuery => onLogs20140328ListLogGroupsForQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListLogGroupsForQuery, Action<string> otherwise)
    {
        if (this == Logs20140328ListLogGroupsForQuery) onLogs20140328ListLogGroupsForQuery();
        else otherwise(Value);
    }
}
