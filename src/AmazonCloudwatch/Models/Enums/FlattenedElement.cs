using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If you set flatten to true, use flattenedElement to specify which element, first or last, to keep. You must specify this parameter if flatten is true
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlattenedElement>))]
public sealed class FlattenedElement : OpenStringEnum<FlattenedElement>
{
    private FlattenedElement(string value) : base(value)
    {
    }

    public static readonly FlattenedElement First = new("first");

    public static readonly FlattenedElement Last = new("last");

    public TResult Match<TResult>(Func<TResult> onFirst, Func<TResult> onLast, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == First => onFirst(),
            _ when this == Last => onLast(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirst, Action onLast, Action<string> otherwise)
    {
        if (this == First) onFirst();
        else if (this == Last) onLast();
        else otherwise(Value);
    }
}
