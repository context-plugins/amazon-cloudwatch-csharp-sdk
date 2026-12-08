using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Use this to specify whether the suppression to be temporary or infinite. If you specify LIMITED, you must also specify a suppressionPeriod. If you specify INFINITE, any value for suppressionPeriod is ignored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SuppressionType>))]
public sealed class SuppressionType : OpenStringEnum<SuppressionType>
{
    private SuppressionType(string value) : base(value)
    {
    }

    public static readonly SuppressionType Limited = new("LIMITED");

    public static readonly SuppressionType Infinite = new("INFINITE");

    public TResult Match<TResult>(Func<TResult> onLimited, Func<TResult> onInfinite, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Limited => onLimited(),
            _ when this == Infinite => onInfinite(),
            _ => otherwise(Value)
        };

    public void Match(Action onLimited, Action onInfinite, Action<string> otherwise)
    {
        if (this == Limited) onLimited();
        else if (this == Infinite) onInfinite();
        else otherwise(Value);
    }
}
