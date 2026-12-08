using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IndexCategory>))]
public sealed class IndexCategory : OpenStringEnum<IndexCategory>
{
    private IndexCategory(string value) : base(value)
    {
    }

    public static readonly IndexCategory Default = new("DEFAULT");

    public static readonly IndexCategory Custom = new("CUSTOM");

    public static readonly IndexCategory Auto = new("AUTO");

    public static readonly IndexCategory Inactive = new("INACTIVE");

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
