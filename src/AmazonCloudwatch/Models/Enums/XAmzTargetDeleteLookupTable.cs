using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLookupTable>))]
public sealed class XAmzTargetDeleteLookupTable : OpenStringEnum<XAmzTargetDeleteLookupTable>
{
    private XAmzTargetDeleteLookupTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLookupTable Logs20140328DeleteLookupTable = new(
        "Logs_20140328.DeleteLookupTable");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteLookupTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteLookupTable => onLogs20140328DeleteLookupTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteLookupTable, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteLookupTable) onLogs20140328DeleteLookupTable();
        else otherwise(Value);
    }
}
