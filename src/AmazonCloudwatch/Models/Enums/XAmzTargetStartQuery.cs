using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartQuery>))]
public sealed class XAmzTargetStartQuery : OpenStringEnum<XAmzTargetStartQuery>
{
    private XAmzTargetStartQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartQuery Logs20140328StartQuery = new("Logs_20140328.StartQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328StartQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328StartQuery => onLogs20140328StartQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328StartQuery, Action<string> otherwise)
    {
        if (this == Logs20140328StartQuery) onLogs20140328StartQuery();
        else otherwise(Value);
    }
}
