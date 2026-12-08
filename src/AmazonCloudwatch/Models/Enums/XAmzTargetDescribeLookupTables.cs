using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLookupTables>))]
public sealed class XAmzTargetDescribeLookupTables : OpenStringEnum<XAmzTargetDescribeLookupTables>
{
    private XAmzTargetDescribeLookupTables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLookupTables Logs20140328DescribeLookupTables = new(
        "Logs_20140328.DescribeLookupTables");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeLookupTables, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeLookupTables => onLogs20140328DescribeLookupTables(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeLookupTables, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeLookupTables) onLogs20140328DescribeLookupTables();
        else otherwise(Value);
    }
}
