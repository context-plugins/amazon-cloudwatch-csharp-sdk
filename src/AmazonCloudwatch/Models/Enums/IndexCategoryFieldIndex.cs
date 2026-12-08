using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The category of the field index: DEFAULT: Fields that CloudWatch Logs indexes by default. Examples include @logStream and @data_format. CUSTOM: Fields that you added manually to the field index policy. CloudWatch Logs always indexes these fields. These fields count toward the quota of 20 fields for each log group. AUTO: Fields that CloudWatch Logs indexes automatically based on your query patterns and usage. These fields do not count toward the field index quota. CloudWatch Logs might update these fields based on changes in your query patterns. To keep a field indexed permanently, add it to an
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexCategoryFieldIndex>))]
public sealed class IndexCategoryFieldIndex : OpenStringEnum<IndexCategoryFieldIndex>
{
    private IndexCategoryFieldIndex(string value) : base(value)
    {
    }

    public static readonly IndexCategoryFieldIndex Default = new("DEFAULT");

    public static readonly IndexCategoryFieldIndex Custom = new("CUSTOM");

    public static readonly IndexCategoryFieldIndex Auto = new("AUTO");

    public static readonly IndexCategoryFieldIndex Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onCustom,
        Func<TResult> onAuto,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Custom => onCustom(),
            _ when this == Auto => onAuto(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onCustom, Action onAuto, Action onInactive, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Custom) onCustom();
        else if (this == Auto) onAuto();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
