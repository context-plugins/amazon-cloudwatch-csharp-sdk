using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLookupTable>))]
public sealed class XAmzTargetGetLookupTable : OpenStringEnum<XAmzTargetGetLookupTable>
{
    private XAmzTargetGetLookupTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLookupTable Logs20140328GetLookupTable = new("Logs_20140328.GetLookupTable");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLookupTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLookupTable => onLogs20140328GetLookupTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLookupTable, Action<string> otherwise)
    {
        if (this == Logs20140328GetLookupTable) onLogs20140328GetLookupTable();
        else otherwise(Value);
    }
}
