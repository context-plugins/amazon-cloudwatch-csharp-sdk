using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchLookupTableApi>))]
public sealed class XAmzTargetAmazonCloudWatchLookupTableApi : OpenStringEnum<XAmzTargetAmazonCloudWatchLookupTableApi>
{
    private XAmzTargetAmazonCloudWatchLookupTableApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchLookupTableApi Logs20140328CreateLookupTable = new(
        "Logs_20140328.CreateLookupTable");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateLookupTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateLookupTable => onLogs20140328CreateLookupTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateLookupTable, Action<string> otherwise)
    {
        if (this == Logs20140328CreateLookupTable) onLogs20140328CreateLookupTable();
        else otherwise(Value);
    }
}
