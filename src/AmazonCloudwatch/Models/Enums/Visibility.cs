using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies whether or not you can view the problem. Updates to ignored problems do not generate notifications.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Visibility>))]
public sealed class Visibility : OpenStringEnum<Visibility>
{
    private Visibility(string value) : base(value)
    {
    }

    public static readonly Visibility Ignored = new("IGNORED");

    public static readonly Visibility Visible = new("VISIBLE");

    public TResult Match<TResult>(Func<TResult> onIgnored, Func<TResult> onVisible, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignored => onIgnored(),
            _ when this == Visible => onVisible(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnored, Action onVisible, Action<string> otherwise)
    {
        if (this == Ignored) onIgnored();
        else if (this == Visible) onVisible();
        else otherwise(Value);
    }
}
