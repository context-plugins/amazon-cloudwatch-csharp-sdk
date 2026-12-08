using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAmazonCloudWatchOperationsApi>))]
public sealed class TypeAmazonCloudWatchOperationsApi : OpenStringEnum<TypeAmazonCloudWatchOperationsApi>
{
    private TypeAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonCloudWatchOperationsApi Explicit = new("EXPLICIT");

    public static readonly TypeAmazonCloudWatchOperationsApi Prefix = new("PREFIX");

    public static readonly TypeAmazonCloudWatchOperationsApi Regex = new("REGEX");

    public TResult Match<TResult>(Func<TResult> onExplicit,
        Func<TResult> onPrefix,
        Func<TResult> onRegex,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Explicit => onExplicit(),
            _ when this == Prefix => onPrefix(),
            _ when this == Regex => onRegex(),
            _ => otherwise(Value)
        };

    public void Match(Action onExplicit, Action onPrefix, Action onRegex, Action<string> otherwise)
    {
        if (this == Explicit) onExplicit();
        else if (this == Prefix) onPrefix();
        else if (this == Regex) onRegex();
        else otherwise(Value);
    }
}
