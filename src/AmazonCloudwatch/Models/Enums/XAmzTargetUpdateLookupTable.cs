using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLookupTable>))]
public sealed class XAmzTargetUpdateLookupTable : OpenStringEnum<XAmzTargetUpdateLookupTable>
{
    private XAmzTargetUpdateLookupTable(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLookupTable Logs20140328UpdateLookupTable = new(
        "Logs_20140328.UpdateLookupTable");

    public TResult Match<TResult>(Func<TResult> onLogs20140328UpdateLookupTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328UpdateLookupTable => onLogs20140328UpdateLookupTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328UpdateLookupTable, Action<string> otherwise)
    {
        if (this == Logs20140328UpdateLookupTable) onLogs20140328UpdateLookupTable();
        else otherwise(Value);
    }
}
