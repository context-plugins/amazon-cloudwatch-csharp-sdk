using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The level of details of the audit findings. Supported values: BRIEF, DETAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailLevel>))]
public sealed class DetailLevel : OpenStringEnum<DetailLevel>
{
    private DetailLevel(string value) : base(value)
    {
    }

    public static readonly DetailLevel Brief = new("BRIEF");

    public static readonly DetailLevel Detailed = new("DETAILED");

    public TResult Match<TResult>(Func<TResult> onBrief, Func<TResult> onDetailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Brief => onBrief(),
            _ when this == Detailed => onDetailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onBrief, Action onDetailed, Action<string> otherwise)
    {
        if (this == Brief) onBrief();
        else if (this == Detailed) onDetailed();
        else otherwise(Value);
    }
}
