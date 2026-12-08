using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Feedback>))]
public sealed class Feedback : OpenStringEnum<Feedback>
{
    private Feedback(string value) : base(value)
    {
    }

    public static readonly Feedback NotSpecified = new("NOT_SPECIFIED");

    public static readonly Feedback Useful = new("USEFUL");

    public static readonly Feedback NotUseful = new("NOT_USEFUL");

    public TResult Match<TResult>(Func<TResult> onNotSpecified,
        Func<TResult> onUseful,
        Func<TResult> onNotUseful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotSpecified => onNotSpecified(),
            _ when this == Useful => onUseful(),
            _ when this == NotUseful => onNotUseful(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotSpecified, Action onUseful, Action onNotUseful, Action<string> otherwise)
    {
        if (this == NotSpecified) onNotSpecified();
        else if (this == Useful) onUseful();
        else if (this == NotUseful) onNotUseful();
        else otherwise(Value);
    }
}
