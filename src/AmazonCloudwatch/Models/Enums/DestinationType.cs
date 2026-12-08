using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of destination for query results.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType S3 = new("S3");

    public static readonly DestinationType LookupTable = new("LOOKUP_TABLE");

    public TResult Match<TResult>(Func<TResult> onS3, Func<TResult> onLookupTable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == LookupTable => onLookupTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action onLookupTable, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == LookupTable) onLookupTable();
        else otherwise(Value);
    }
}
